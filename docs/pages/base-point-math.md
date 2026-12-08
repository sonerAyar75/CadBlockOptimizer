# How the base point change works {#base_point_math}

[TOC]

## The reference transform

A block reference displays a point `p` of its definition at

\f[ T(p) = P + L\,(p - B) \f]

where

- \f$B\f$ is the definition's base point (AutoCAD: `BlockTableRecord.Origin`),
- \f$P\f$ is the reference's insertion point (`BlockReference.Position`),
- \f$L\f$ is the linear part: rotation, scale, mirror and normal.

\f$T\f$ is `BlockReference.BlockTransform`, converted to the domain as
CadBlockOptimizer.Domain.Geometry.Transform3D.

## Goal

Make a picked point \f$N\f$ (in block coordinates) the new base point, so that
new inserts attach at \f$N\f$, while every existing reference looks exactly the same.

## Two coordinated changes

CadBlockOptimizer.Domain.Blocks.BasePointRelocation computes both:

1. **Shift the definition** by \f$S = B - N\f$. Every object moves, and \f$N\f$
   lands on \f$B\f$. The base point value itself stays unchanged.
2. **Move every insertion point** by \f$\Delta P = L\,(N - B)\f$.

After both changes a shifted point \f$p + S\f$ is displayed at

\f[ P + L(N - B) + L\big((p + B - N) - B\big) = P + L(p - B) = T(p) \f]

so nothing moves on screen, and the insertion point becomes
\f$P + L(N - B) = T(N)\f$, exactly where the picked point was displayed.

\f$\Delta P\f$ uses only \f$L\f$, so CadBlockOptimizer.Domain.Geometry.Transform3D.TransformVector
(which ignores translation) computes it directly from `BlockTransform`.

## From picked point to block coordinates

The user picks a point in the current UCS. The command converts it to WCS,
and the use case maps it into block coordinates with the inverse of the
picked reference's transform: \f$N = T^{-1}(\text{picked})\f$. A reference
with a zero scale has no inverse, so it is rejected.

Any reference of the block may be picked; all references share the same
definition, so they all yield the same \f$N\f$ for the same displayed point.

## Why not change `Origin` instead?

Setting `BlockTableRecord.Origin` to \f$N\f$ and moving the references would
also keep static blocks in place. Experiments on dynamic blocks showed that
the anonymous representations then go out of step after the next grip edit,
whereas shifting the contents keeps every parameter consistent. Using one
method for every block kind keeps the behaviour predictable.

## Attributes

`AttributeReference` objects store their own positions. The insertion point
is changed by setting `Position` directly (not with `TransformBy`), which
leaves them untouched, and therefore visually still. `AttributeDefinition`
objects belong to the definition and shift with it, so future inserts and
`ATTSYNC` stay consistent.
