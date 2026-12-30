# Unity vehicle sample provenance

Source: https://github.com/SunnyValleyStudio/Tips-for-writing-cleaner-code-in-Unity-
Unity's official article: https://discussions.unity.com/t/tips-for-writing-cleaner-code-in-unity-that-scales-part-7-building-a-clean-modular-vehicle-controller-in-unity/1711536
Imported on 2026-12-30 from the main branch.
Source commit: 33ad3f8b7659febb1efcbc90fc289ab4cc174b82.

Included: Article 7 Result vehicle controller, engine, wheel control, input interface and feedback scripts; Unity Standard Assets SkyCar model, materials and textures. These are sample assets, not a Hub template. The project uses the supplied CarController, CarEngine, CarStats and WheelControl directly. MissionInput implements the supplied IVehicleInput interface for keyboard and multitouch.

The repository LICENSE is preserved as LICENSE.txt (Unity Companion License notice). The README's different license label is not substituted for that notice.

Local modifications: CarController feedback references have null guards so the same driving system runs without audio sources. Vehicle parameters, scene assembly, mission, input, city geometry and chase camera are project-specific. Materials are adapted to the Built-in pipeline. No music, recordings from the series or actor likenesses are included.
