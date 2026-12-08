# Changelog

All notable changes to this project are documented in this file. The format
is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the
project follows [Semantic Versioning](https://semver.org/).

## [1.0.0] - 2026-12-08

### Added

- `CBO_OPTIMIZE`: Optimize Block dialog that applies every change below in
  one undo step.
- `CBO_BASEPOINT`: change a block's base point while every reference keeps
  its position; options to flatten the contents and to override the base
  point Z to 0. Static and dynamic blocks (without a Base Point parameter).
- `CBO_FLATTEN`: flatten block contents onto the base point elevation.
- Block contents: color (including true colors), layer, linetype and
  lineweight for every object and for the attributes of existing references.
- Block references: move the references in model space and layouts to a
  layer; set nested references to layer 0 and ByBlock.
- Units and scale: block unit with insertion factor preview, scale
  uniformly, allow exploding, and normalization of a common reference scale
  into the block definition.
- Removal of duplicate objects and combination of overlapping collinear
  lines inside a block, with a tolerance.
- Doxygen documentation and unit tests for the domain and application layers.
