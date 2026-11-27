using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Units
{
    public abstract class Unit : IUnit
    {
        public int Id { get; set; }
        public string TypeName { get; protected set; }
        public int Health { get; protected set; }
        public char MapSymbol { get; protected set; }
        public IWeapons Weapon { get; protected set; }
        public virtual ConsoleColor DisplayColor => ConsoleColor.White;
        public IMovement Movement { get; protected set; }
        public ICoordinates Position { get; set; }
        public string SquadName { get; set; } = string.Empty;
        public IUnitState State { get; set; } = new HealthyState();
        public virtual string PerformMove(string direction, bool moved)
        {
            if (!moved)
            {
                return $"[{TypeName} #{Id}] не може рухатися {direction} (межа фронту або клітинка зайнята), позиція: ({Position.x}, {Position.y})";
            }

            return $"[{TypeName} #{Id}] рухається {direction} ({Movement.Name}: {Movement.Move()}) -> нові координати ({Position.x}, {Position.y})";
        }

        public virtual string PerformAttack()
        {
            return $"[{TypeName} #{Id}] б'ється ({Weapon.Name}: {Weapon.Attack()}, шкода {Weapon.Damage}) на позиції ({Position.x}, {Position.y})";
        }

        protected Unit(string typeName, int health, char mapSymbol, IWeapons weapon, IMovement movement)
        {
            TypeName = typeName;
            Health = health;
            MapSymbol = mapSymbol;
            Weapon = weapon;
            Movement = movement;
            Position = new ICoordinates { x = 0, y = 0 };
        }

        public abstract IUnit Clone();

        public string GetFullInfo()
        {
            return $"[{TypeName} #{Id}] Стан: {State.StateName} | HP: {Health} | Зброя: {Weapon.Name} (шкода {Weapon.Damage}) | " +
                   $"Пересування: {Movement.Name} (швидкість {Movement.Speed}) | Координати: ({Position.x}, {Position.y})";
        }
    }
}
