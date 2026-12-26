import csv
import unittest
from pathlib import Path
from tempfile import TemporaryDirectory

from analyze_skill_usage import summarize


class UsageTests(unittest.TestCase):
    def sample(self, events):
        with TemporaryDirectory() as folder:
            path = Path(folder) / "CampaignCombat-test.tsv"
            with path.open("w", encoding="utf-8-sig", newline="") as stream:
                rows = csv.writer(stream, delimiter="\t")
                rows.writerow(["utc", "class", "board", "enemy", "heroHP", "event", "detail"])
                for event, detail in events:
                    rows.writerow(["2026-12-26", "FutureWarrior", "Jacob", "Sower", "23", event, detail])
            return summarize([path], bosses=True)

    def test_skipped_and_unaffordable_are_distinct(self):
        rows, fights = self.sample([
            ("boss-contact", ""), ("formation", "Sower, Warrior, False Prophet"),
            ("skill-choice", "v90 | attack | Cleave | 4 | Attack:0,Cleave:4,Power:7,Truth:3 | 6 | 3 |  | 3"),
            ("answer", "1 | Cleave | Medium | id | Correct | damage"),
            ("skill-impact", "Cleave | 4 | 6 | 2 | 1"),
            ("skill-activation", "Double Strike"),
            ("post-victory", ""),
        ])
        stats = {key[-1]: value for key, value in rows.items()}
        self.assertEqual(stats["Power"]["offered"], 1)
        self.assertEqual(stats["Power"]["affordable"], 0)
        self.assertEqual(stats["Truth"]["affordable"], 1)
        self.assertEqual(stats["Truth"]["picked"], 0)
        self.assertEqual(stats["Cleave"]["picked"], 1)
        self.assertEqual(stats["Cleave"]["net"], 6)
        self.assertEqual(stats["Cleave"]["paid"], 4)
        self.assertEqual(stats["Double Strike"]["uses"], 1)
        self.assertEqual(fights[0]["first_down"], 1)
        self.assertEqual(fights[0]["outcome"], "won")

    def test_legacy_counts_only_enemy_losses(self):
        rows, fights = self.sample([
            ("boss-contact", ""), ("formation", "Sower, Warrior"),
            ("question", "1 | defense | None | Hard | id"),
            ("answer", "1 | Block | Hard | id | Incorrect | 1 FallenAngel Covered    ·    Hero Strike −2 · Fallen"),
            ("question", "1 | attack | None | Medium | id"),
            ("answer", "1 | Truth | Medium | id | Correct | 2 Warrior Sword of Truth −4 · Fallen"),
        ])
        self.assertEqual(fights[0]["first_down"], 2)
        self.assertEqual(fights[0]["defense"], 1)
        self.assertEqual(fights[0]["attack"], 1)
        self.assertEqual(fights[0]["outcome"], "incomplete")
        self.assertTrue(all("offered" not in value for value in rows.values()))


if __name__ == "__main__":
    unittest.main()
