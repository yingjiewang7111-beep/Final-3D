# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
One problem I met was making Katamari drop an item when it hits an obstacle. At first, it didn't work. After a (really long) check of the collider settings, I found out it is because my Katamari was using a trigger collider. So, instead of changing the physics settings, I moved the obstacle logic into OnTriggerEnter() in Katamari.cs, since it was already working for collecting. I also use Debug.Log() to check whether the obstacle was detected and whether the drop was called. This helped me ensure that the trigger was working and that the item was being dropped.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
I like the interior design of the 2D game: it's cozy and minimalist, with all the gameplay and animations you'd expect, and it runs quite smoothly. However, there could be more interactive items to add fun and challenge. Also, the items don't interact very well with the interior design.for example, the apple placed directly on a platform looks a bit out of place. Maybe it could be placed on a taller table instead. (But in a way, this kind of illogical placement might also help players immediately recognize that it's definitely something they can kick.)

#### Report 2
The feeling of finally collecting an item is very rewarding. So personally speaking, the biggest issue is probably that the deer's movement speed is slightly too fast for this environment design. While moving, it's hard to clearly identify where the collectible items are, and it's easy to run into obstacles. I'd also suggest placing the smallest collectible items closest to the player's starting position, so that subsequent collection is more convenient and the player doesn't have to make a detour right at the beginning, which can feel a bit frustrating. (Of course, if this is intentional to increase the difficulty, that's fine too.)

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)