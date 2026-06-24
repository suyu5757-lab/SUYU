# Image Skill

This folder groups the three image-related Stable Diffusion skills:

- `image-copy`: extract reusable positive and negative prompts from reference images.
- `image-blending`: fuse a character and a scene into one coherent prompt with matching style, placement, lighting, and shadows.
- `image-explore`: transform an existing character or scene prompt into new usable prompt concepts.

Use these skills together as a workflow:

1. Use `image-copy` to reproduce or extract a prompt from an image.
2. Use `image-explore` when the copied character or scene needs redesign, originalization, restaging, expansion, or scale correction.
3. Use `image-blending` when a character prompt and scene prompt need to become one integrated final prompt.
