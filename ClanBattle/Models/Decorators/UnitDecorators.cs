using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Decorators
{
    public abstract class UnitDecorator : IUnit
    {
        protected readonly IUnit _wrappedUnit;
        public string SquadName
        {
            get => _wrappedUnit.SquadName;
            set => _wrappedUnit.SquadName = value;
        }

        public IUnitState State
        {
            get => _wrappedUnit.State;
            set => _wrappedUnit.State = value;
        }

        protected UnitDecorator(IUnit unit)
        {
            _wrappedUnit = unit;
        }

        public int Id
        {
            get => _wrappedUnit.Id;
            set => _wrappedUnit.Id = value;
        }

        public string TypeName => _wrappedUnit.TypeName;
        public int Health => _wrappedUnit.Health;
        public char MapSymbol => _wrappedUnit.MapSymbol;
        public virtual ConsoleColor DisplayColor => _wrappedUnit.DisplayColor;
        public IWeapons Weapon => _wrappedUnit.Weapon;       
        public IMovement Movement => _wrappedUnit.Movement;
        public virtual string PerformMove(string direction, bool moved) => _wrappedUnit.PerformMove(direction, moved);
        public virtual string PerformAttack() => _wrappedUnit.PerformAttack();

        public ICoordinates Position                       
        {
            get => _wrappedUnit.Position;
            set => _wrappedUnit.Position = value;
        }

        public virtual string GetFullInfo() => _wrappedUnit.GetFullInfo();
        public abstract IUnit Clone();
    }

    public class ColorDecorator : UnitDecorator
    {
        public string ColorName { get; }
        public ConsoleColor Color { get; }

        public ColorDecorator(IUnit unit, string colorName, ConsoleColor color) : base(unit)
        {
            ColorName = colorName;
            Color = color;
        }

        public override ConsoleColor DisplayColor => Color;

        public override string GetFullInfo() =>
            $"{base.GetFullInfo()} | Колір: {ColorName}";

        public override IUnit Clone() =>
            new ColorDecorator(_wrappedUnit.Clone(), ColorName, Color);
    }

    public class HeightDecorator : UnitDecorator
    {
        public int HeightCm { get; }

        public HeightDecorator(IUnit unit, int heightCm) : base(unit)
        {
            HeightCm = heightCm;
        }

        public override string GetFullInfo() =>
            $"{base.GetFullInfo()} | Зріст: {HeightCm} см";

        public override IUnit Clone() =>
            new HeightDecorator(_wrappedUnit.Clone(), HeightCm);
    }

    public class ClothingDecorator : UnitDecorator
    {
        public string ClothingType { get; }

        public ClothingDecorator(IUnit unit, string clothingType) : base(unit)
        {
            ClothingType = clothingType;
        }

        public override string GetFullInfo() =>
            $"{base.GetFullInfo()} | Одяг: {ClothingType}";

        public override IUnit Clone() =>
            new ClothingDecorator(_wrappedUnit.Clone(), ClothingType);
    
    
    }
    }
