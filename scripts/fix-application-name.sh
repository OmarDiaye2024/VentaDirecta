#!/usr/bin/env bash
set -euo pipefail

if [ -d "VentaDirecta.Aplication" ]; then
  echo "Moving VentaDirecta.Aplication -> VentaDirecta.Application"
  mkdir -p VentaDirecta.Application
  shopt -s dotglob || true
  for item in VentaDirecta.Aplication/*; do
    [ -e "$item" ] || continue
    git mv "$item" "VentaDirecta.Application/" || mv "$item" "VentaDirecta.Application/"
  done
  rmdir VentaDirecta.Aplication 2>/dev/null || true
  git add -A
  git commit -m "Fix: rename VentaDirecta.Aplication -> VentaDirecta.Application"
  echo "Move complete."
else
  echo "No VentaDirecta.Aplication folder found."
fi