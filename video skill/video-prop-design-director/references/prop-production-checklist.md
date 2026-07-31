# Prop Production Checklist

Use this checklist for detailed A-level prop design, audits, or regulator readiness reviews.

## A-Level Readiness Gate

- Story function is explicit: plot driver, clue, weapon, tool, container, reward, costume-adjacent item, vehicle, package, UI/device, food, furniture, artifact, or environmental prop.
- Visibility is explicit: close-up, medium shot, background, repeated, first frame, last frame, or Seedance reference.
- Object category and function cannot drift into another item type.
- Silhouette is locked: outline, proportions, thickness, height/width/depth, symmetry/asymmetry, distinctive profile.
- Structure is locked: handles, straps, buttons, caps, openings, hinges, seams, fasteners, screens, wheels, blades, lenses, compartments, nozzles, labels, attachments, or wearable/held points.
- Materials are locked: metal, glass, plastic, fabric, leather, paper, ceramic, stone, wood, rubber, liquid, food, organic material, matte/glossy, translucent, reflective, worn, dusty, wet, cracked, dented, scratched, rusty, polished.
- Color and markings are locked: dominant color, accents, trim, pattern, symbol, non-readable label area, no fake logo unless supplied.
- Scale is locked against at least one anchor: hand, face, torso, table, shelf, door, vehicle, floor tile, room, street, or architecture.
- State is locked when relevant: open/closed, full/empty, on/off, broken/intact, clean/dirty, dry/wet, new/aged, folded/unfolded, assembled/disassembled.
- Interaction is locked when relevant: grip, contact body part, pressure, occlusion, strap path, hand shadow, object shadow, reflection, surface contact.
- Must avoid blocks wrong object type, broken geometry, wrong material, wrong scale, readable text/logo drift, extra accessories, scene takeover, and unwanted people/hands for isolated sheets.

## Production Output Decision

Require `Pxxx_DES_master_v01` when the item is A-level or recurring.
Require `Pxxx_DETAIL_v01` when small structure, material, interface, label area, mechanism, or craftsmanship affects recognition.
Generate `Pxxx_STATE_v01` only when the storyboard needs a visible state change. In ordinary cases, keep state as a text note inside the prop bible or prompt pack.
Generate `Pxxx_SCALE_v01` only when scale is visually fragile or critical. In ordinary cases, keep scale as a text note against hand, body, tabletop, floor, vehicle, architecture, or other anchors.
Require `Pxxx_INTERACT_plan_v01` when a character touches, wears, carries, uses, opens, activates, breaks, exchanges, or inspects the item.
Plan `BLEND_Pxxx_...` when the final shot needs character-item, item-scene, or full character-item-scene integration, but run/request the fusion test only after the required character, scene, and prop base assets are complete.

## Common Failure Modes

- Pretty object with no functional structure.
- Product-photo item that cannot be held or used by the character.
- Close-up prop with fake readable text or unstable logo artifacts.
- Item scale changing between shots.
- Material changing from metal to plastic, glass to crystal, leather to fabric, or paper to metal.
- Decorative details spreading into character costume or scene architecture during fusion.
- Low-resolution crop treated as final A-level asset.
- Prop master generated in a cinematic scene, making object identity hard to reuse.
- Missing contact logic for hand-held, worn, or surface-resting props.

## Audit Status Labels

Ready: all required project files exist, Generated Prop Image QA is Approved, regulator can create Asset Registrations, and no A-level blockers remain. If any required output is only planned, status remains partial.
Needs design: identity, silhouette, structure, material, or state is underspecified.
Needs detail: master exists but small structure/material/readability is not production-safe.
Needs scale: item size cannot be trusted across character or scene use.
Needs fusion: item is interactive or scene-dependent and needs regulator-controlled `video-fusion-production-director` work after character, scene, and prop base assets are approved.
Needs user confirmation: story function, text/logo policy, exact state, or object category is ambiguous.
Reject: asset conflicts with story, style, continuity, geometry, scale, safety, or production use.
## Prop Prompt QA Checklist

Use this checklist before approving any A-level prop prompt for generation.

- Prompt uses OpenAI Image / Image 2 natural-language fields without model-specific parameter syntax.
- Required prompt fields are present: intent, reference roles, identity, silhouette, structure, materials, color/marking policy, state, scale, camera, lighting, background, preserve, avoid, generation notes, and size.
- Prop identity matches the story role and cannot drift into a different object category.
- Silhouette, structure, material, condition, and scale are specific enough for generation.
- Text policy is safe: no readable date, logo, QR code, serial number, exact UI, or signage unless explicitly supplied and accepted.
- Isolated prop sheets block unwanted hands, people, scene takeover, clutter, and accidental character/item/scene fusion.
- `STATE` and `SCALE` are conditional, not automatic deliverables.
- `BLEND_Pxxx_...` is recorded only as a later need until character, scene, and prop base assets are complete.
- Decision is one of: `Approved`, `Needs revision`, or `Blocked`.
- If `Needs revision`, the response includes a corrected rewritten prompt pack and marks the old prompt as unusable.
## Generated Asset Two-Attempt Rule

Use this rule after image generation, not before generation.

- Attempt 1 failure: identify concrete visual failures and allow one targeted prompt revision when the object category and production direction are still basically correct.
- Attempt 2 failure: stop incremental revisions and rebuild the prompt from the design bible plus observed failures.
- Rebuild prompts must explicitly block repeated failure modes such as wrong cultural object type, wrong scale, wrong material, product-photo drift, scene takeover, fake readable text, logo artifacts, and missing story function.
- The rebuilt prompt becomes a new prompt candidate and must pass the Prompt QA Gate before generation.
