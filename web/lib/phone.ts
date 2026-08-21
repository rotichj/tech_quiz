import type { Country } from "./types";

/** Country calling codes for the four markets this app supports. */
export const COUNTRY_CALLING_CODES: Record<Country, string> = {
  Kenya: "254",
  Uganda: "256",
  Tanzania: "255",
  Rwanda: "250",
};

function isSupportedCountry(country?: string): country is Country {
  return Object.prototype.hasOwnProperty.call(COUNTRY_CALLING_CODES, country ?? "");
}

/**
 * Kenya, Uganda, Tanzania, and Rwanda all share the East African mobile numbering
 * convention: a 9-digit subscriber number, either dialed locally with a leading 0
 * (e.g. "0712 345 678") or internationally with the country's calling code in place
 * of the 0 (e.g. "+254 712 345 678"). Spaces and dashes are ignored.
 */
export function isValidPhone(phone: string, country?: string): boolean {
  const normalized = phone.trim().replace(/[\s-]/g, "");
  if (!normalized) {
    return false;
  }

  if (isSupportedCountry(country)) {
    const code = COUNTRY_CALLING_CODES[country];
    return new RegExp(`^(0\\d{9}|\\+${code}\\d{9})$`).test(normalized);
  }

  // No (or unrecognized) country selected yet — fall back to a generic check so the
  // field doesn't block typing before the country dropdown has been touched.
  return /^(0\d{9}|\+\d{9,15})$/.test(normalized);
}

export function phoneHint(country?: string): string {
  const code = isSupportedCountry(country) ? COUNTRY_CALLING_CODES[country] : "254";
  return `e.g. 0712345678 or +${code}712345678`;
}
