# Neon Harbor Radio Metadata Pack

This directory contains data-only radio and ambient audio metadata for the standalone browser first-person game. It defines fictional stations, ambient loop descriptors, transition stingers, and DJ bark text. It does not include audio binaries.

Files:

- `manifest.json` - Lists the radio pack JSON files for asset discovery.
- `radio-stations.json` - Station identities, host IDs, schedule blocks, music profiles, and linked bark/stinger pools.
- `ambient-loops.json` - District and safehouse ambient loop metadata with mix hints and fictional audio paths.
- `stingers.json` - Short radio transition and world event stinger metadata.
- `dj-barks.json` - Original short DJ bark lines grouped by station, host, and tag.

Content rules:

- All names, hosts, stations, lines, and paths are fictional Neon Harbor content.
- Bark text must not quote or imitate real copyrighted lyrics.
- Descriptions should remain atmospheric and non-actionable.
- IDs are stable snake-case style strings. Add new records with new IDs instead of renaming existing ones.
- `fictionalAudioPath` values are placeholders for future generated or original audio assets.
