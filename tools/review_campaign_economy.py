"""Reconcile local silver logs and compare when shops are affordable along modeled routes."""
import argparse
import csv
import json
from collections import Counter, defaultdict
from dataclasses import dataclass, field
from decimal import Decimal, ROUND_HALF_UP
from pathlib import Path


def fields(row):
    return dict(token.split("=", 1) for token in row["detail"].split("|", 1)[0].split() if "=" in token)


@dataclass
class Attempt:
    board: str
    hero: str
    opening: int
    anchored: bool
    balance: int = field(init=False)
    cleared: bool = False
    closed: bool = False
    discrepancies: int = 0
    visits: int = 0
    wear: int = 0
    items_used: int = 0
    health_recovered: int = 0
    faith_recovered: int = 0
    transactions: int = 0
    sources: Counter = field(default_factory=Counter)

    def __post_init__(self):
        self.balance = self.opening

    def transaction(self, event):
        before, after, delta = (int(event[name]) for name in ("before", "after", "delta"))
        self.discrepancies += before != self.balance or before + delta != after or min(before, after) < 0
        self.balance = after
        self.transactions += 1
        self.sources[event["source"]] += delta

    def snapshot(self, balance):
        if self.balance != balance:
            self.discrepancies += 1
            self.balance = balance

    def row(self):
        status = ("mismatch" if self.discrepancies else "reconciled"
                  if self.anchored and (self.closed or self.cleared and self.board == "Wilderness")
                  else "partial")
        return {
            "board": self.board, "hero": self.hero, "status": status, "opening_silver": self.opening,
            "closing_silver": self.balance, "observed_transactions": self.transactions,
            "merchant_visits": self.visits, "durability_used": self.wear, "cleared": self.cleared,
            "item_uses_logged": self.items_used, "service_hp_change": self.health_recovered,
            "service_faith_change": self.faith_recovered,
            "balance_discrepancies": self.discrepancies,
            "net_by_source": "|".join(f"{k}={v}" for k, v in sorted(self.sources.items())),
        }


def observe(logs):
    history = defaultdict(Counter)
    evidence = []
    for path in sorted(logs.glob("CampaignCombat-*.tsv")):
        active = None
        key = None
        with path.open(encoding="utf-8-sig", newline="") as stream:
            for row in csv.DictReader(stream, delimiter="\t"):
                event = row["event"]
                board = row["board"]
                if row["detail"] is None:
                    active = None
                    continue
                new_key = row["save"], row["class"], board
                if new_key != key or event in ("board-start", "logging-off", "logging-on", "board-defeat"):
                    active = None
                key = new_key
                if event in ("board-start", "post-victory", "boss-defeated", "inn-finish", "item-used"):
                    history[board][event] += 1
                if active is not None and event == "item-used":
                    active.items_used += 1
                if event not in ("board-start", "logging-on") and not event.startswith("economy-"):
                    continue
                values = fields(row)
                if active is None:
                    silver = values.get("silver", values.get("before"))
                    if not silver:
                        continue
                    active = Attempt(board, row["class"], int(silver), event == "board-start")
                    evidence.append(active)
                if event == "economy-silver":
                    active.transaction(values)
                elif event == "economy-wear":
                    active.wear += int(values["durability"])
                elif event == "economy-recovery":
                    active.health_recovered += int(values["hp"])
                    active.faith_recovered += int(values["faith"])
                elif event == "economy-visit":
                    active.visits += 1
                    active.snapshot(int(values["silver"]))
                elif event in ("economy-clear", "economy-exit"):
                    active.snapshot(int(values["silver"]))
                    if event == "economy-clear":
                        active.cleared = True
                    else:
                        active.closed = True
                        active = None
    return [attempt.row() for attempt in evidence], [
        {"board": board, **{key: counts[key] for key in
                           ("board-start", "post-victory", "boss-defeated", "inn-finish", "item-used")}}
        for board, counts in sorted(history.items())
    ]


def runtime_rules(path):
    shops = defaultdict(dict)
    services = {}
    with path.open(encoding="utf-8-sig", newline="") as stream:
        for row in csv.DictReader(stream, delimiter="\t"):
            board, item = row["board"], row["item"]
            price, quantity = int(row["price"]), int(row["quantity"])
            if board == "*":
                services[item] = price
            else:
                shops[board][item] = quantity, price
    return shops, services


def money(value):
    return "" if value is None else Decimal(value).quantize(Decimal(".01"), rounding=ROUND_HALF_UP)


def project(inputs, rules):
    shops, services = runtime_rules(rules)
    assumptions = json.loads(inputs.read_text(encoding="utf-8"))["rows"]
    profiles = {
        "FutureWarrior": ("Bread", "OilAndWine", "WaterCruse"),
        "BibleScholar": ("WaterCruse", "Bread", "OilAndWine"),
        "Watchman": ("OilAndWine", "Bread", "WaterCruse"),
    }
    output = []
    for route in dict.fromkeys(row["style"] for row in assumptions):
        boards = [row for row in assumptions if row["style"] == route]
        for hero, provisions in profiles.items():
            for timing, share in (("early", Decimal(".25")), ("late", Decimal(".75"))):
                silver = Decimal(0)
                pack_rank = 1 if hero == "BibleScholar" else 0
                for row in boards:
                    board = row["board"]
                    entry = silver
                    low_share = Decimal(str(row["lowShare"]))
                    contact_income = row["finiteWins"] * (
                        services["LowContact"] * low_share + services["Contact"] * (1 - low_share))
                    patrol_income = row["repeatWins"] * services["Contact"]
                    income = contact_income + patrol_income
                    stock = {item: units for item, (units, _) in shops.get(board, {}).items()}
                    prices = {item: price for item, (_, price) in shops.get(board, {}).items()}
                    purchased = Counter()
                    denied = Counter()
                    spend = 0
                    arrival = entry + income * share if stock else None
                    if arrival is not None:
                        silver = arrival
                        prices["Inn"] = services["Inn"]
                        prices["Repair"] = row["repairPurchases"]
                        stock.update({"Inn": 1, "Repair": 1})

                        def buy(item):
                            nonlocal silver, spend
                            price = prices[item]
                            if silver < price:
                                denied["cash"] += 1
                                return False
                            silver -= price
                            spend += price
                            stock[item] -= 1
                            purchased[item] += 1
                            return True

                        if row["innStays"]:
                            buy("Inn")
                        if row["repairPurchases"]:
                            buy("Repair")

                        for _ in range(row["recoveryPurchases"]):
                            available = [item for item in provisions if stock.get(item, 0)]
                            for item in available:
                                if silver >= prices[item]:
                                    buy(item)
                                    break
                            else:
                                denied["cash" if available else "stock"] += 1

                        if hero == "FutureWarrior" and board == "Genesis" and route != "Direct":
                            buy("CampArmor")
                        if route != "Direct" and board in ("Abraham", "Jacob", "Joseph", "Moses"):
                            upgrade = ("MediumBackpack", 2) if pack_rank == 1 else ("SmallBackpack", 1)
                            if pack_rank < 2 and stock.get(upgrade[0], 0) and buy(upgrade[0]):
                                pack_rank = upgrade[1]
                        if route == "Completionist" and board == "Moses" and stock.get("MediumCampingGear", 0):
                            buy("MediumCampingGear")

                    clear_income = row["clears"] * services["Clear"]
                    silver = entry + income + clear_income - spend
                    output.append({
                        "route": route, "hero": hero, "timing": timing, "board": board,
                        "entry_silver": money(entry), "modeled_contact_income": money(contact_income),
                        "modeled_repeat_income": money(patrol_income), "pre_clear_visit_silver": money(arrival),
                        "spend": spend, "clear_income": clear_income, "closing_silver": money(silver),
                        "unfunded_units": denied["cash"], "unavailable_units": denied["stock"],
                        "purchases": "|".join(f"{item}={count}" for item, count in purchased.items()),
                    })
    return output


def write(path, rows, columns=None):
    with path.open("w", encoding="utf-8", newline="") as stream:
        writer = csv.DictWriter(stream, fieldnames=columns or list(rows[0]))
        writer.writeheader()
        writer.writerows(rows)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--logs", type=Path, default=Path.home() / "AppData/LocalLow/DefaultCompany/Invisible Wars/PlaytestLogs")
    parser.add_argument("--assumptions", type=Path, default=Path("work/EquipmentEconomyAudit/Model_defaults.json"))
    parser.add_argument("--output", type=Path, default=Path("work/EconomyPhase2D"))
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    attempts, history = observe(args.logs)
    write(args.output / "observed_wallets.csv", attempts, list(Attempt("", "", 0, False).row()))
    write(args.output / "observed_log_coverage.csv", history,
          ["board", "board-start", "post-victory", "boss-defeated", "inn-finish", "item-used"])
    projection = project(args.assumptions, args.output / "rules.tsv")
    write(args.output / "projected_visits.csv", projection)
    print(f"{len(attempts)} recorded wallet segments, {sum(a['status'] == 'reconciled' for a in attempts)} reconciled, "
          f"{sum(a['status'] == 'mismatch' for a in attempts)} with discrepancies")
    print(f"{len(projection)} projected board rows across {len({row['board'] for row in projection})} modeled boards")


if __name__ == "__main__":
    main()
