# StateMachine2D — лабораторная работа №5

## Описание

Демонстрация паттерна State (Finite State Machine) на примере противника в 2D-игре с видом сверху. Противник патрулирует территорию, обнаруживает игрока, атакует, отступает при низком здоровье и восстанавливается.

## Запуск

1. Установить Godot Engine 4.7 .NET и совместимый .NET SDK.
2. Скачать или клонировать репозиторий.
3. Импортировать файл `project.godot` в Godot.
4. Собрать C# проект и запустить главную сцену `Main.tscn` (F5).

## Управление

| Клавиша | Действие |
|---|---|
| W, A, S, D | Перемещение |
| ЛКМ | Атака ближайшего врага в радиусе удара |
| Esc | Выход из игры |

При смерти игрока появляется экран Game Over с кнопками перезапуска и выхода. При смерти врага его объект удаляется.

## Структура сцен

- `Main.tscn` — игровая карта, игрок, противник, точки патрулирования, стены, GameManager и GameOverUI.
- `Player.tscn` — управляемый персонаж, коллизия, спрайт, полоска здоровья и компоненты здоровья и атаки.
- `Enemy.tscn` — противник, коллизия, спрайт, полоска здоровья, название состояния, компоненты и машина состояний.
- `GameOverUI.tscn` — интерфейс смерти игрока.

Иерархия противника (компоненты могут быть сгруппированы в отдельной ноде):

```text
Enemy (CharacterBody2D)
├── Sprite2D
├── CollisionShape2D
├── StateLabel
├── HealthBar
├── HealthComponent
├── MoveComponent
├── DetectionComponent
├── AttackComponent
└── StateMachine
    ├── Patrol
    ├── Chase
    ├── Attack
    ├── Retreat
    └── Recovery
```

## Архитектура

| Класс | Назначение |
|---|---|
| State | Абстрактный класс с методами Enter, Process и Exit |
| StateMachine | Хранит активное состояние и выполняет переключения по запросам состояний |
| EnemyState | Базовый класс состояний противника, предоставляет доступ к Enemy |
| HealthComponent | Получение урона, лечение, сигнал Died |
| MoveComponent | Перемещение к цели, от цели и остановка |
| DetectionComponent | Определение расстояния до игрока и проверка радиусов |
| AttackComponent | Нанесение урона с задержкой между ударами |
| Enemy | Связывание компонентов, отображение состояния и обработка смерти |
| Player | Управление игроком, выбор цели атаки и обработка смерти |
| GameOverUI | Экран поражения, перезапуск и выход |
| GameManager | Выход по Esc |

Машина состояний не принимает игровых решений самостоятельно. Каждое состояние проверяет условия в Process и вызывает ChangeState. При переключении вызывается Exit старого состояния, затем Enter нового. В каждый момент активно только одно состояние.

## Состояния противника

| Состояние | Поведение | Цвет |
|---|---|---|
| Patrol | Движение между точками патрулирования | Синий |
| Chase | Преследование игрока | Оранжевый |
| Attack | Остановка и периодическое нанесение урона | Красный |
| Retreat | Движение от игрока | Фиолетовый |
| Recovery | Остановка и восстановление здоровья | Зелёный |

## Диаграмма переходов

```mermaid
stateDiagram-v2
    [*] --> Patrol
    Patrol --> Chase: Игрок обнаружен
    Patrol --> Retreat: HP <= 25%
    Chase --> Patrol: Цель потеряна
    Chase --> Attack: Цель в радиусе атаки
    Chase --> Retreat: HP <= 25%
    Attack --> Chase: Цель вне радиуса атаки
    Attack --> Retreat: HP <= 25%
    Retreat --> Recovery: Безопасная дистанция или тайм-аут
    Recovery --> Patrol: HP >= 80%, цель далеко
    Recovery --> Chase: HP >= 80%, цель обнаружена
    Recovery --> Attack: HP >= 80%, цель рядом
```

Смерть обрабатывается отдельно через сигнал Died, а не через дополнительное состояние. Тайм-аут отступления позволяет перейти к восстановлению, даже если враг упёрся в стену.

## UML-диаграмма классов

```mermaid
classDiagram
    class State {
        <<abstract>>
        +StateMachine Machine
        +Enter()
        +Process(delta)
        +Exit()
    }
    class StateMachine {
        +State InitialState
        +State CurrentState
        +Node Entity
        +ChangeState(newState)
    }
    class EnemyState {
        <<abstract>>
        #Enemy Enemy
    }
    State <|-- EnemyState
    EnemyState <|-- PatrolState
    EnemyState <|-- ChaseState
    EnemyState <|-- AttackState
    EnemyState <|-- RetreatState
    EnemyState <|-- RecoveryState
    StateMachine "1" *-- "1..*" State
    State --> StateMachine : Machine
    EnemyState --> Enemy
    Enemy *-- StateMachine
    Enemy *-- HealthComponent
    Enemy *-- MoveComponent
    Enemy *-- DetectionComponent
    Enemy *-- AttackComponent
    Player *-- HealthComponent
    Player *-- AttackComponent
    Player --> GameOverUI
    AttackComponent --> HealthComponent : TakeDamage
    DetectionComponent --> Player : Target
    class HealthComponent {
        +CurrentHealth
        +MaxHealth
        +IsDead
        +TakeDamage(damage)
        +Heal(amount)
        +Died
    }
    class MoveComponent {
        +Move(direction)
        +MoveTo(target)
        +MoveAway(target)
        +Stop()
    }
    class DetectionComponent {
        +GetDistance()
        +CanDetect()
        +CanAttack()
        +IsSafe()
    }
    class AttackComponent {
        +Damage
        +Cooldown
        +Attack(target)
    }
    class GameOverUI {
        +ShowGameOver()
    }
    class GameManager
```

## Проверка механик

1. Запустить игру и наблюдать патрулирование врага вдали от игрока.
2. Приблизиться к врагу: он должен начать преследование.
3. Подойти ближе: враг должен остановиться и наносить урон.
4. Отойти: враг должен вернуться к преследованию, а при потере цели — к патрулированию.
5. Нанести врагу три удара при стандартном уроне 25 и начальном здоровье 100. При 25 HP враг должен начать отступление.
6. Дождаться восстановления: враг должен сменить состояние при достижении 80% здоровья.
7. Для проверки смерти врага можно временно установить урон игрока равным 100. Враг должен исчезнуть.
8. Позволить врагу снизить здоровье игрока до нуля. Должен появиться экран Game Over, игровая логика должна остановиться.
9. Проверить кнопки перезапуска и выхода, а также клавишу Esc.

## Настройка

Игровые параметры доступны в инспекторе через `[Export]`: скорость движения, максимальное здоровье, урон, задержка атак, радиусы обнаружения, атаки и безопасной дистанции, пороги здоровья и время отступления. Ссылки на компоненты, состояния и точки патрулирования также назначаются в инспекторе. Игрок должен состоять в группе `player`, противник — в группе `enemy`.
