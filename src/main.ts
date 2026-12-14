import { practiceBoard } from './content/practice-board';
import { advance, rollSixSidedDie } from './rules/movement';
import './style.css';

const board = document.querySelector('#board-spaces');
const roll = document.querySelector<HTMLButtonElement>('#roll-die');
const reset = document.querySelector<HTMLButtonElement>('#reset-board');
const status = document.querySelector('#board-status');

if (!board || !roll || !reset || !status) {
  throw new Error('The practice board is missing a required element.');
}

const spaces = practiceBoard.map((name) => {
  const space = document.createElement('li');
  space.textContent = name;
  board.append(space);
  return space;
});

const finish = spaces.length - 1;
let position = 0;

function renderBoard(): void {
  spaces.forEach((space, index) => {
    if (index === position) {
      space.setAttribute('aria-current', 'step');
    } else {
      space.removeAttribute('aria-current');
    }
  });

  if (roll) roll.disabled = position === finish;
}

roll.addEventListener('click', () => {
  const result = rollSixSidedDie(Math.random);
  position = advance(position, result, finish);
  renderBoard();
  status.textContent = position === finish
    ? `You rolled ${result} and reached the Boss space.`
    : `You rolled ${result} and landed on ${practiceBoard[position]}.`;
});

reset.addEventListener('click', () => {
  position = 0;
  renderBoard();
  status.textContent = 'You’re at Start. Roll the die to move.';
  roll.focus();
});

renderBoard();
