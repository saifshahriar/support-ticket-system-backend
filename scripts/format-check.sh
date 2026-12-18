#!/usr/bin/env bash
# Verifies that every C# source file already matches the repository
# .clang-format style. Fails with a non-zero exit code when any file
# needs reformatting.
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$root"

mapfile -t files < <(
  find . -name '*.cs' -not -path './.git/*' -not -path '*/obj/*' \
    -not -path '*/bin/*'
)

failed=0
for file in "${files[@]}"; do
  # clang-format exits 0 even when it reports violations, so the
  # warnings it writes to stderr are what signal a mismatch.
  warnings="$(clang-format --style=file --dry-run "$file" 2>&1 >/dev/null || true)"

  if [ -n "$warnings" ]; then
    echo "needs format: $file"
    failed=1
  fi
done

if [ $failed -ne 0 ]; then
  echo "Formatting check failed. Run ./scripts/format.sh"
  exit 1
fi

echo "Format check passed (${#files[@]} file(s))."
