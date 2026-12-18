#!/usr/bin/env bash
# Formats every C# source file in the solution with the repository
# .clang-format style. Run it before committing - no unformatted code
# is allowed to land on the branch.
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$root"

mapfile -t files < <(
  find . -name '*.cs' -not -path './.git/*' -not -path '*/obj/*' \
    -not -path '*/bin/*'
)

if [ ${#files[@]} -eq 0 ]; then
  echo "No C# files found."
  exit 0
fi

clang-format --style=file -i "${files[@]}"
echo "Formatted ${#files[@]} file(s)."
