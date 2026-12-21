import { nextName } from "./names.js";


const MIN_MOVES = 3;
const MAX_MOVES = 99;
const MOVES_STEP = 2;
const DRAG_ANIMATION_MS = 150;
const MAX_NAME_LENGTH = 24;
const EMPTY_NAME_TEXT = 'Move names cannot be empty.';
const LONG_NAME_TEXT = `Move names cannot be longer than ${MAX_NAME_LENGTH} characters.`;
const DUPLICATE_NAME_TEXT = 'This name is already used by another move.';

const modalBox = document.getElementById('settings');
const listBox = document.getElementById('move-list');
const saveButton = document.getElementById('save-settings');
const addButton = document.getElementById('add-moves');
const removeButton = document.getElementById('remove-moves');

function createRow(name) {
  const input = document.createElement('input');
  input.type = 'text';
  input.className = 'form-control';
  input.value = name;
  input.setAttribute('aria-label', 'Move name');
  input.addEventListener('input', () => input.classList.remove('is-invalid'));

  const feedback = document.createElement('div');
  feedback.className = 'invalid-feedback';

  const field = document.createElement('div');
  field.className = 'flex-grow-1';
  field.append(input, feedback);

  const handle = document.createElement('span');
  handle.className = 'drag-handle';
  handle.textContent = '\u2630';
  handle.setAttribute('aria-hidden', 'true');

  const item = document.createElement('li');
  item.className = 'list-group-item d-flex align-items-start gap-2';
  item.append(handle, field);
  return item;
}

function updateButtons() {
    const count = listBox.children.length;
    addButton.disabled  = count + MOVES_STEP > MAX_MOVES;
    removeButton.disabled = count - MOVES_STEP < MIN_MOVES;
}

function renderList(moves){
    listBox.replaceChildren(...moves.map(createRow));
    updateButtons();
}

function currentNames() {
  return Array.from(listBox.querySelectorAll('input'), (input) => input.value.trim());
}

function findProblem(name, seen) {
  if (name.length === 0) {
    return EMPTY_NAME_TEXT;
  }
  if (name.length > MAX_NAME_LENGTH){
    return LONG_NAME_TEXT;
  }
  if (seen.has(name.toLowerCase())){
    return DUPLICATE_NAME_TEXT;
  }
  return null;
}

function validate() {
  const seen = new Set();
  let valid = true;

  for (const row of listBox.children) {
    const input = row.querySelector('input');
    const name = input.value.trim();
    const problem = findProblem(name, seen);

    input.classList.toggle('is-invalid', problem !== null);
    row.querySelector('.invalid-feedback').textContent = problem ?? '';
    seen.add(name.toLowerCase());
    valid = valid && problem === null;
  }
  return valid;
}

function addMoves(){
    for (let i = 0; i < MOVES_STEP; i++) {
        listBox.append(createRow(nextName(currentNames())));
    }

    listBox.lastElementChild.scrollIntoView({ block: 'nearest'});
    updateButtons();
}

function removeMoves() {
    for (let i = 0; i < MOVES_STEP; i++) {
        listBox.lastElementChild.remove();
    }
    updateButtons();
}

export function initSettings({ getMoves, onSave }) {
    new Sortable(listBox, { handle: '.drag-handle', animation: DRAG_ANIMATION_MS });
    modalBox.addEventListener('show.bs.modal', () => renderList(getMoves()));

    addButton.addEventListener('click', addMoves);
    removeButton.addEventListener('click', removeMoves);

    saveButton.addEventListener('click', () => {
        if (!validate()){
            return;
        }
        bootstrap.Modal.getInstance(modalBox).hide();
        onSave(currentNames());
    });
}