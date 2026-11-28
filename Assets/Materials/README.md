# Vocabulary glass shader

The hammer game uses [VocabularyGlassShards.shader](VocabularyGlassShards.shader) and its [shard material](M_VocabularyGlassShards.mat) to animate the selected box after an answer. The question controller determines whether the answer is correct before the effect begins.

[VocabularyGlassBreak](../Scripts/Vocabulary/Presentation/VocabularyGlassBreak.cs) swaps the shell to the [shard mesh](../CustomAssets/Models/VocabularyGlass.asset) and drives three shader properties on the renderer. `_BaseColor` supplies the answer tint, `_Flight` advances the animation from 0 to 1, and `_Burst` selects the stronger outward motion for a correct answer or the dropping motion for an incorrect answer.

The vertex shader reads each shard's pivot and random seed from the first texture-coordinate channel. It uses those values to stagger release, rotate pieces and move them apart. Vertex color carries the bevel information used to highlight cut edges. A replacement mesh needs the same vertex data for the effect to render as designed.

[Object presentation and timing](../Scripts/Vocabulary/Presentation/README.md) · [Project README](../../README.md)
