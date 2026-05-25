export const WEATHER_PROFILES = Object.freeze([
  freezeProfile({
    id: "glowclear",
    name: "Glowclear",
    summary: "Clean sightlines under steady signlight.",
    weight: 20,
    districts: Object.freeze({ rust_quay: 3, glass_market: 2 }),
    gameplay: Object.freeze({
      visibilityMultiplier: 1,
      footTrafficMultiplier: 1,
      policeVisibilityMultiplier: 1,
      vehicleGripMultiplier: 1
    }),
    visual: Object.freeze({
      skyTint: "#071923",
      fogTint: "#183a46",
      fogDensity: 0.012,
      precipitation: "none",
      precipitationIntensity: 0,
      puddleGloss: 0.22,
      neonBloom: 0.74,
      windSpeed: 0.12
    })
  }),
  freezeProfile({
    id: "signmist",
    name: "Signmist",
    summary: "Soft vapor catches every storefront color.",
    weight: 16,
    districts: Object.freeze({ lantern_row: 4, glass_market: 2 }),
    gameplay: Object.freeze({
      visibilityMultiplier: 0.72,
      footTrafficMultiplier: 0.92,
      policeVisibilityMultiplier: 0.7,
      vehicleGripMultiplier: 0.98
    }),
    visual: Object.freeze({
      skyTint: "#0a1720",
      fogTint: "#4db9d6",
      fogDensity: 0.026,
      precipitation: "mist",
      precipitationIntensity: 0.18,
      puddleGloss: 0.34,
      neonBloom: 0.92,
      windSpeed: 0.08
    })
  }),
  freezeProfile({
    id: "copperfall",
    name: "Copperfall",
    summary: "Warm rain turns alleys reflective and loud.",
    weight: 14,
    districts: Object.freeze({ rust_quay: 4, tideworks: 2 }),
    gameplay: Object.freeze({
      visibilityMultiplier: 0.82,
      footTrafficMultiplier: 0.84,
      policeVisibilityMultiplier: 0.78,
      vehicleGripMultiplier: 0.88
    }),
    visual: Object.freeze({
      skyTint: "#13151a",
      fogTint: "#8a5a3d",
      fogDensity: 0.019,
      precipitation: "rain",
      precipitationIntensity: 0.48,
      puddleGloss: 0.72,
      neonBloom: 0.82,
      windSpeed: 0.26
    })
  }),
  freezeProfile({
    id: "prism_squall",
    name: "Prism Squall",
    summary: "Fast rain bands scatter neon across the harbor glass.",
    weight: 9,
    districts: Object.freeze({ tideworks: 4, skyline_pier: 2 }),
    gameplay: Object.freeze({
      visibilityMultiplier: 0.58,
      footTrafficMultiplier: 0.72,
      policeVisibilityMultiplier: 0.6,
      vehicleGripMultiplier: 0.74
    }),
    visual: Object.freeze({
      skyTint: "#06111f",
      fogTint: "#667cff",
      fogDensity: 0.034,
      precipitation: "rain",
      precipitationIntensity: 0.86,
      puddleGloss: 0.9,
      neonBloom: 1,
      windSpeed: 0.68
    })
  }),
  freezeProfile({
    id: "static_veil",
    name: "Static Veil",
    summary: "Fine electric haze makes distant corners feel uncertain.",
    weight: 10,
    districts: Object.freeze({ skyline_pier: 4, lantern_row: 2 }),
    gameplay: Object.freeze({
      visibilityMultiplier: 0.5,
      footTrafficMultiplier: 0.76,
      policeVisibilityMultiplier: 0.54,
      vehicleGripMultiplier: 0.94
    }),
    visual: Object.freeze({
      skyTint: "#100d1e",
      fogTint: "#b25bff",
      fogDensity: 0.042,
      precipitation: "haze",
      precipitationIntensity: 0.28,
      puddleGloss: 0.38,
      neonBloom: 0.96,
      windSpeed: 0.18
    })
  }),
  freezeProfile({
    id: "saltglare",
    name: "Saltglare",
    summary: "Dry harbor shine sharpens shadows and reflective metal.",
    weight: 11,
    districts: Object.freeze({ storm_drains: 3, coral_heights: 2, rust_quay: 1 }),
    gameplay: Object.freeze({
      visibilityMultiplier: 1.08,
      footTrafficMultiplier: 1.04,
      policeVisibilityMultiplier: 1.12,
      vehicleGripMultiplier: 1
    }),
    visual: Object.freeze({
      skyTint: "#12212a",
      fogTint: "#d5f1ff",
      fogDensity: 0.008,
      precipitation: "none",
      precipitationIntensity: 0,
      puddleGloss: 0.14,
      neonBloom: 0.62,
      windSpeed: 0.22
    })
  })
]);

const DEFAULT_WEATHER = WEATHER_PROFILES[0];
const WEATHER_BY_ID = new Map(WEATHER_PROFILES.map((profile) => [profile.id, profile]));

export function chooseWeather(day, districtId = "") {
  const normalizedDay = normalizeDay(day);
  const normalizedDistrictId = normalizeId(districtId);
  const weightedProfiles = WEATHER_PROFILES.map((profile) => ({
    profile,
    weight: Math.max(1, profile.weight + (profile.districts[normalizedDistrictId] || 0))
  }));
  const totalWeight = weightedProfiles.reduce((total, item) => total + item.weight, 0);
  let roll = seededUnit(`${normalizedDay}:${normalizedDistrictId}`) * totalWeight;

  for (const item of weightedProfiles) {
    roll -= item.weight;
    if (roll <= 0) {
      return item.profile;
    }
  }

  return DEFAULT_WEATHER;
}

export function weatherVisualParams(weatherId) {
  const profile = WEATHER_BY_ID.get(normalizeId(weatherId)) || DEFAULT_WEATHER;
  return Object.freeze({ ...profile.visual });
}

function freezeProfile(profile) {
  return Object.freeze({
    ...profile,
    gameplay: Object.freeze({ ...profile.gameplay }),
    visual: Object.freeze({ ...profile.visual })
  });
}

function normalizeDay(day) {
  const number = Number(day);
  return Number.isFinite(number) ? Math.max(1, Math.floor(number)) : 1;
}

function normalizeId(value) {
  return String(value ?? "").trim().toLowerCase();
}

function seededUnit(seed) {
  const text = String(seed);
  let hash = 2166136261;

  for (let index = 0; index < text.length; index += 1) {
    hash ^= text.charCodeAt(index);
    hash = Math.imul(hash, 16777619);
  }

  return (hash >>> 0) / 4294967295;
}
