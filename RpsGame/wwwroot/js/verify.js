const ALGORITHM = { name: 'HMAC', hash: 'SHA-256' };
const HEX_RADIX = 16;
const BYTE_HEX_LENGTH = 2;

const hexToBytes = (hex) => Uint8Array.from(hex.match(/../g), (pair) => parseInt(pair, HEX_RADIX));

const bytesToHex = (buffer) => Array.from(new Uint8Array(buffer), (byte) => byte.toString(HEX_RADIX).padStart(BYTE_HEX_LENGTH, '0')).join('');

export async function verifyCommitment(keyHex, move, hmacHex) {
  const key = await crypto.subtle.importKey('raw', hexToBytes(keyHex), ALGORITHM, false, ['sign']);
  const signature = await crypto.subtle.sign(ALGORITHM, key, new TextEncoder().encode(move));
  return bytesToHex(signature) === hmacHex.toLowerCase();
}