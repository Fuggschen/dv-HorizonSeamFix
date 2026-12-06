# Horizon Seam Fix

A Derail Valley mod that fixes the shaky seam along the horizon. It is most visible at night, when everything below the horizon looks shifted and wobbles as you turn the camera.

## Cause

The game lights stations at night with a huge box-shaped light volume. Its faces are so large that the GPU places the light a few pixels off, which creates a seam where two faces meet.

## Fix

The mod replaces that box with the same box made of many small triangles. The night lighting stays the same, and the seam is gone.

## Install

Install with Unity Mod Manager, or copy the `HorizonSeamFix` folder into `Derail Valley\Mods`.
