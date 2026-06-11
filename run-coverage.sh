#!/usr/bin/env bash
set -euo pipefail

RESULTS_DIR="TestResults"
REPORT_DIR="$RESULTS_DIR/report"

rm -rf "$RESULTS_DIR"
mkdir -p "$RESULTS_DIR"

dotnet test \
  --coverage \
  --results-directory "$RESULTS_DIR" \
  --coverage-output-format xml \
  --verbosity quiet

COVERAGE_FILE="$(find "$RESULTS_DIR" -maxdepth 1 -type f -name '*.xml' | head -n 1)"

if [ -z "$COVERAGE_FILE" ]; then
  echo "No coverage XML file was generated."
  exit 1
fi

reportgenerator \
  -reports:"$COVERAGE_FILE" \
  -targetdir:"$REPORT_DIR" \
  -verbosity:Warning

echo "Coverage report generated at: $REPORT_DIR"

open "$REPORT_DIR/index.html"