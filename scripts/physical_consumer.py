"""Shared physical package consumer checks."""
import importlib.util
from pathlib import Path

import preview
from qualify_listeners import require


def load(name):
    spec = importlib.util.spec_from_file_location(name, Path(__file__).with_name(name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


builder = load("build-consumers")
consumer = load("test-consumers")


def verify_restore(args, artifacts, platform):
    manifest = preview.verify(args.feed.resolve(), args.version, args.commit, args.digest)
    for name in (builder.CORE, builder.CORE + "." + platform):
        file = f"{name}.{args.version}.nupkg"
        require(preview.sha(artifacts / file) == manifest["sha256"][file], "Consumer package hash mismatch")
