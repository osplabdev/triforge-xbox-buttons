#!/usr/bin/env bash
# Builds the mod and packs it as download/BotonesXbox-<version>.tfmod.
# Usage: TRIFORGE=/path/to/Triforge ./build.sh     (needs the .NET 9 SDK)
set -euo pipefail
HERE="$(cd "$(dirname "$(readlink -f "$0")")" && pwd)"
: "${TRIFORGE:?Set TRIFORGE to the folder where Triforge is installed}"
TRIFORGE="$(readlink -f "$TRIFORGE")"
WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT

export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
VERSION="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$HERE/BotonesXbox.csproj")"
mkdir -p "$HERE/download"
dotnet build "$HERE/BotonesXbox.csproj" -c Release -v quiet -o "$WORK/BotonesXbox" -p:TriforgeDir="$TRIFORGE/" \
  -p:BaseIntermediateOutputPath="$WORK/obj/" -p:MSBuildProjectExtensionsPath="$WORK/obj/"
cd "$TRIFORGE"
# The package's name and description are written in the language of the system: always English here.
LC_ALL=C.UTF-8 ./Triforge --pack "$WORK/BotonesXbox" --pack-assets "$HERE/Package" --pack-out "$HERE/download/BotonesXbox-$VERSION.tfmod"
