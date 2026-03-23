# Taiga: Survival (Unity / Android)

Полноценный каркас мобильной 3D-игры в жанре **Open World Survival** в сеттинге сибирской тайги.

## Технологии
- Unity 2022.3 LTS+
- C#
- URP (рекомендуется для Android)

## Ключевые системы
- Процедурная генерация мира 8–12 км² (чанки, биомы, POI)
- Survival-механики: здоровье, голод, жажда, температура, энергия, болезни/травмы
- Инвентарь, предметы, стаки, быстрые слоты
- Крафт по рецептам (инструменты, оружие, выживание, одежда)
- AI животных (стаи волков, территориальные медведи, травоядные)
- Строительство (костёр, хижина, склад, забор, ловушки)
- Квестовая система (основная линия + сайд-квесты)
- Погода + цикл дня/ночи (снег, дождь, туман, метель)
- Мобильный UI (виртуальный джойстик, атака, взаимодействие, инвентарь/карта)
- Главное меню, меню настроек и переключение сетевого режима
- Оптимизация Android: LOD, light baking, texture atlases, world chunk streaming

## Структура
См. `Assets/Scripts`:
- `Core` — инициализация, game loop, настройки, выбор сетевого режима, загрузка сцен
- `World` — генерация мира/чанков/биомов, время суток
- `Survival` — параметры выживания игрока
- `Inventory` — предметы и инвентарь
- `Crafting` — рецепты и крафт
- `AI` — животные и их поведение
- `Building` — размещение построек
- `Quests` — квестовая логика
- `UI` — мобильный HUD, главное меню и контролы
- `Audio` — ambient/audio-слои
- `Data` — ScriptableObject-конфиги

## Сцены
### `MainMenu`
Содержит:
- `GameBootstrap`
- `GameSettings` (или prefab через `GameBootstrap`)
- `NetworkSessionManager` (или prefab через `GameBootstrap`)
- `SceneFlowController`
- Canvas с `MainMenuController` и `SettingsMenuController`

Кнопки меню:
- **Single Player** — offline-режим
- **Host Private** — локальный host-режим по коду комнаты
- **Join Private** — подключение по коду комнаты
- **Dedicated Server** — подключение к выделенному серверу
- **Settings** — звук, качество, чувствительность, invert Y
- **Quit** — выход из игры

### `Main`
Содержит:
- `GameBootstrap`, `WorldGenerator`, `WeatherSystem`, `DayNightCycle`
- `Player` с `CharacterController`, `PlayerSurvivalController`, `PlayerInventory`
- Canvas с `MobileHUDController`

## Быстрый старт в Unity
1. Создать новый 3D(URP) проект и скопировать папку `TaigaSurvival/Assets`.
2. Добавить две сцены в Build Settings:
   - `MainMenu`
   - `Main`
3. Создать SO-ассеты:
   - `ItemDefinition` для ресурсов/инструментов/еды/одежды
   - `CraftRecipe` для рецептов
   - `BiomeDefinition` для биомов
   - `AnimalDefinition` для животных
4. Собрать сцену `MainMenu`:
   - `GameBootstrap`
   - `SceneFlowController`
   - `MainMenuController`
   - `SettingsMenuController`
   - UI-кнопки, `InputField` для room/join code, `Text` для статуса подключения
5. Собрать сцену `Main`:
   - `GameBootstrap`, `WorldGenerator`, `WeatherSystem`, `DayNightCycle`
   - `Player` с `CharacterController`, `PlayerSurvivalController`, `PlayerInventory`
   - Canvas с `MobileHUDController`
6. Проставить ссылки через Inspector.
7. Android Build Settings:
   - IL2CPP, ARM64, Texture Compression ASTC
   - Target Frame Rate 30/60 (динамически)

## Почему раньше игра могла не запускаться
На предыдущем этапе в репозитории не было отдельного слоя меню/выбора сцены/сетевого режима. Теперь добавлены:
- `MainMenuController`
- `SettingsMenuController`
- `GameSettings`
- `NetworkSessionManager`
- `SceneFlowController`

Это даёт стартовую точку входа в проект: сначала открывается меню, затем игрок выбирает offline/network режим и только после этого попадает в сцену выживания.

## Тестирование
- Быстрая статическая проверка каркаса:
  - `python TaigaSurvival/Tools/validate_scaffold.py`
- Подробный ручной план для Unity/Android: `TaigaSurvival/TEST_PLAN.md`

## Главная сюжетная линия (по умолчанию)
1. Найти обломки вертолёта
2. Найти карту региона
3. Найти старую радиостанцию
4. Починить генератор
5. Подать сигнал спасателям

## Примечание
Репозиторий содержит **производственный каркас** и архитектуру систем. Для выпуска готовой игры требуется заполнить контентом (модели, анимации, звук, VFX, UI-арт, баланс, дизайн уровней, QA), а для полноценного мультиплеера — подключить реальный транспорт (например, Mirror/Netcode for GameObjects/Photon) к `NetworkSessionManager`.
