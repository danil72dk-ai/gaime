# Taiga: Survival — Test Plan (Android + Unity)

## 1) Быстрые автопроверки (вне Unity)
```bash
python TaigaSurvival/Tools/validate_scaffold.py
```
Проверяет:
- наличие ключевых игровых систем;
- namespace во всех C# скриптах;
- базовый размер мира по умолчанию.

## 2) Проверки в Unity Editor (Play Mode)

### 2.0 Main Menu / Settings / Network
- Сцена `MainMenu` открывается первой и показывает кнопки: Single Player, Host, Join, Settings, Quit.
- Переход в Settings изменяет громкость, качество, чувствительность и сохраняет значения в `PlayerPrefs`.
- Переход в Network позволяет выбрать: offline / host private / join private / dedicated server.
- После выбора режима запускается сцена `Main`, а текст статуса показывает текущий network mode и join code.

### 2.1 Survival Loop
- Запустить сцену Main на 10–15 минут симуляции.
- Убедиться, что Hunger/Thirst/Energy убывают.
- При холодной погоде температура падает заметно быстрее.
- При критических значениях здоровье начинает снижаться.

### 2.2 HUD / Mobile UI
- Ползунки HUD должны обновляться в реальном времени по данным survival.
- Виртуальный джойстик должен отдавать ненулевой вектор при drag.

### 2.3 Crafting / Inventory
- Добавить в инвентарь входные ресурсы рецепта.
- Вызвать Craft(recipe): после craftTime ресурсы списаны, результат добавлен.
- Проверить edge-case: при нехватке ресурсов крафт не стартует.

### 2.4 Building
- На валидной поверхности TryBuild возвращает true и спавнит префаб.
- При отсутствии материалов или попадания raycast — false.

### 2.5 AI Animals
- PackPredator: волки преследуют игрока в detectionRange.
- TerritorialPredator: медведь атакует только в пределах territoryRadius.
- Herbivore: олень/лось убегает от игрока.

### 2.6 World/Weather
- При перемещении игрока чанки подгружаются/выгружаются.
- Погода циклически меняется (Rain/Snow/Fog/Blizzard).
- День/ночь изменяет положение и интенсивность Sun.

## 3) Android Device Smoke Test
- Build IL2CPP ARM64 (ASTC).
- На устройстве проверить:
  - FPS в целевом диапазоне (30/60);
  - отсутствие крэшей при 15–20 мин. сессии;
  - корректную работу touch-контролов;
  - стабильную память при длительном перемещении по миру.
