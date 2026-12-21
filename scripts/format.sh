#!/usr/bin/env bash
# Formats the sources in this repository:
#
#   *.cs             - clang-format, using the repository .clang-format
#   *.sln *.slnx     - xmlformat, 4-space indent
#   *.csproj *.xml   - xmlformat, 4-space indent
#   *.json           - biome
#
# Run it before committing - no unformatted code is allowed to land on
# the branch.
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$root"

mapfile -t sources < <(
  find . \( -name '*.cs' -o -name '*.sln' -o -name '*.slnx' \
    -o -name '*.csproj' -o -name '*.xml' -o -name '*.json' \) \
    -not -path './.git/*' -not -path '*/obj/*' -not -path '*/bin/*'
)

if [ ${#sources[@]} -eq 0 ]; then
  echo "No source files found."
  exit 0
fi

cs_files=()
xml_files=()
json_files=()

for file in "${sources[@]}"; do
  case "$file" in
    *.cs) cs_files+=("$file") ;;
    *.json) json_files+=("$file") ;;
    *) xml_files+=("$file") ;;
  esac
done

if [ ${#cs_files[@]} -gt 0 ]; then
  clang-format --style=file -i "${cs_files[@]}"
  echo "Formatted ${#cs_files[@]} C# file(s)."
fi

if [ ${#xml_files[@]} -gt 0 ]; then
  for file in "${xml_files[@]}"; do
    # xmlformat drops the byte order mark, which .NET project files
    # carry, so it is put back afterwards.
    had_bom=0
    if [ "$(head -c 3 "$file" | xxd -p)" = "efbbbf" ]; then
      had_bom=1
    fi

    tmp="$(mktemp)"

    if xmlformat --indent 4 --eof-newline --outfile "$tmp" \
      "$file" >/dev/null 2>&1; then
      if [ "$had_bom" -eq 1 ]; then
        printf '\xef\xbb\xbf' > "$file"
      else
        : > "$file"
      fi
      cat "$tmp" >> "$file"
    else
      echo "Failed to format $file" >&2
      rm -f "$tmp"
      exit 1
    fi

    rm -f "$tmp"
  done

  echo "Formatted ${#xml_files[@]} XML file(s)."
fi

if [ ${#json_files[@]} -gt 0 ]; then
  for file in "${json_files[@]}"; do
    # biome drops the byte order mark when it rewrites a file, so it
    # is put back afterwards.
    had_bom=0
    if [ "$(head -c 3 "$file" | xxd -p)" = "efbbbf" ]; then
      had_bom=1
    fi

    biome format --write "$file" >/dev/null

    if [ "$had_bom" -eq 1 ] \
      && [ "$(head -c 3 "$file" | xxd -p)" != "efbbbf" ]; then
      printf '\xef\xbb\xbf' > "$file.bom"
      cat "$file" >> "$file.bom"
      mv "$file.bom" "$file"
    fi
  done

  echo "Formatted ${#json_files[@]} JSON file(s)."
fi
