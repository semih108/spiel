# Validation — 2026-12-30

Unity 6000.7.1f1, macOS Apple Silicon development build.

- BuildPipeline: succeeded.
- Real WheelCollider acceleration: after 5 seconds z=86.11 m, speed=93.88 km/h.
- Braking: after 3 seconds speed=0.037 km/h.
- Steering: heading changed as expected.
- Real collision against a temporary collider reduced mission condition.
- Recovery reset velocity and returned the car to the road.
- Paused mission timer remained unchanged.
- Entering the hospital finish zone produced the win state.
- Expired timer produced the loss state.
- Runtime smoke test exited 0 with MISSION_SMOKE_PASSED.
- Rendered preview inspected; mirrored world signage corrected.

The automated test isolates traffic so vehicle-control measurements are repeatable. Interactive traffic and the chase-camera view were inspected in the rendered scene. This is not a full playthrough or device performance test. Android/iOS builds and real touch devices have not been tested.
