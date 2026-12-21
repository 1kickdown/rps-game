const NOUNS = [
  'Osiris', 'Fire', 'Borg', 'Thor', 'Hydra', 'Phoenix', 'Kraken', 'Zeus', 'Anubis', 'Storm',
  'Shadow', 'Titan', 'Comet', 'Dragon', 'Golem', 'Raven', 'Sphinx', 'Viking', 'Wraith', 'Yeti',
  'Atlas', 'Ember', 'Frost', 'Gryphon', 'Odin', 'Pegasus', 'Quasar', 'Samurai', 'Tempest', 'Valkyrie',
];
const ADJECTIVES = [
  'Swift', 'Silent', 'Crimson', 'Golden', 'Frozen', 'Ancient', 'Wild', 'Mighty', 'Hidden', 'Cosmic',
  'Brave', 'Dark', 'Electric', 'Fierce', 'Glorious', 'Iron', 'Jade', 'Lunar', 'Mystic', 'Noble',
  'Obsidian', 'Rapid', 'Sacred', 'Savage', 'Silver', 'Solar', 'Thunder', 'Velvet', 'Wicked', 'Zealous',
];

const SEPARATOR = ' ';

const pick = (items) => items[Math.floor(Math.random() * items.length)];

export function nextName(used) {
  const taken = new Set(used.map((name) => name.toLowerCase()));
  const isFree = (name) => !taken.has(name.toLowerCase());

  const nouns = NOUNS.filter(isFree);
  if (nouns.length > 0) {
    return pick(nouns);
  }

  const pairs = ADJECTIVES.flatMap((adjective) => NOUNS.map((noun) => adjective + SEPARATOR + noun));
  return pick(pairs.filter(isFree));
}