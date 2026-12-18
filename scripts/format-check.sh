#!/usr/bin/env bash
# Verifies that the sources in this repository already match the
# formatting rules:
#
#   *.cs             - clang-format, using the repository .clang-format
#   *.sln *.slnx     - xmlformat, 4-space indent
#   *.csproj *.xml   - xmlformat, 4-space indent
#   *.json           - biome
#
# Fails with a non-zero exit code when any file needs reformatting.
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$root"

mapfile -t sources < <(
  find . \( -name '*.cs' -o -name '*.sln' -o -name '*.slnx' \
    -o -name '*.csproj' -o -name '*.xml' -o -name '*.json' \) \
    -not -path './.git/*' -not -path '*/obj/*' -not -path '*/bin/*'
)

failed=0

# xmlformat rewrites the whole document, so a file is considered
# formatted when formatting it again produces no change.
xml_is_formatted() {
  local file="$1"
  local had_bom=0
  local tmp

  if [ "$(head -c 3 "$file" | xxd -p)" = "efbbbf" ]; then
    had_bom=1
  fi

  tmp="$(mktemp)"

  if ! xmlformat --indent 4 --eof-newline --outfile "$tmp" \
    "$file" >/dev/null 2>&1; then
    rm -f "$tmp"
    return 1
  fi

  if [ "$had_bom" -eq 1 ]; then
    printf '\xef\xbb\xbf' > "$tmp.bom"
    cat "$tmp" >> "$tmp.bom"
    mv "$tmp.bom" "$tmp"
  fi

  if cmp -s "$file" "$tmp"; then
    rm -f "$tmp"
    return 0
  fi

  rm -f "$tmp"
  return 1
}

for file in "${sources[@]}"; do
  case "$file" in
    *.cs)
      # clang-format exits 0 even when it reports violations, so the
      # warnings it writes to stderr are what signal a mismatch.
      warnings="$(
        clang-format --style=file --dry-run "$file" 2>&1 >/dev/null || true
      )"

      if [ -n "$warnings" ]; then
        echo "needs format: $file"
        failed=1
      fi
      ;;
    *.json)
      # biome exits non-zero when a file is not formatted.
      if ! biome format "$file" >/dev/null 2>&1; then
        echo "needs format: $file"
        failed=1
      fi
      ;;
    *)
      if ! xml_is_formatted "$file"; then
        echo "needs format: $file"
        failed=1
      fi
      ;;
  esac
done

if [ $failed -ne 0 ]; then
  echo "Formatting check failed. Run ./scripts/format.sh"
  exit 1
fi

echo "Format check passed (${#sources[@]} file(s))."
