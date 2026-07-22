## Тема

Создание интерактивного портала в Unity для мгновенного переноса игрока между двумя игровыми локациями с исследованием влияния активации и деактивации областей на производительность сцены.

## Версия Unity

Проект разработан в **Unity 6.3**.  
При реализации использовались стандартные средства Unity: `GameObject.SetActive`, `Trigger Collider`, `CharacterController`, UI Canvas, Particle System, Unity Profiler и New Input System.

## Реализовано

- две отличающиеся игровые области: `Location_A` и `Location_B`;
- видимые порталы с частицами и подсветкой;
- телепортация игрока через `Trigger Collider`;
- затемнение экрана при переходе между локациями;
- переключение режимов активности локаций;
- сбор показателей `FPS`, `Frame Time`, `Objects`, `Renderers`, `Colliders`, `Triangles`, `Vertices`, `Texture Memory`;
- автоматический txt-отчёт по замерам;
- анализ производительности сцены с использованием Unity Profiler.

## Управление

- `WASD` — движение;
- мышь — обзор;
- `1` — режим двух активных локаций;
- `2` — режим одной активной локации;
- `F9` — создать txt-отчёт замеров;
- `F10` — вывести путь к txt-отчёту в Console.

## Основные скрипты

- `PortalTeleporter.cs`
- `LocationSwitchManager.cs`
- `ScreenFader.cs`
- `SimplePlayerController.cs`
- `SceneStatsCounter.cs`
- `PerformanceDisplay.cs`
- `ResearchReportWriter.cs`
- `RotatingObject.cs`