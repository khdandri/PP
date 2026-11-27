using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Units
{
    public class HealthyState : IUnitState
    {
        private const int HitChancePercent = 40;

        public string StateName => "Здоровий";
        public bool IsOutOfBattle => false;

        public string HandleForward(IUnit unit, Func<bool> tryMove, Random random)
        {
            bool moved = tryMove();
            string result = unit.PerformMove("вперед", moved);

            if (random.Next(100) < HitChancePercent)
            {
                unit.State = new WoundedState();
                result += " -> ПОРАНЕННЯ! Стан: Поранений";
            }

            return result;
        }

        public string HandleBackward(IUnit unit, Func<bool> tryMove)
        {
            bool moved = tryMove();
            return unit.PerformMove("назад", moved);
        }

        public string HandleFight(IUnit unit, Random random)
        {
            string result = unit.PerformAttack();

            if (random.Next(100) < HitChancePercent)
            {
                unit.State = new WoundedState();
                result += " -> ПОРАНЕННЯ! Стан: Поранений";
            }

            return result;
        }
    }

    public class WoundedState : IUnitState
    {
        private const int HitChancePercent = 40;

        public string StateName => "Поранений";
        public bool IsOutOfBattle => false;

        public string HandleForward(IUnit unit, Func<bool> tryMove, Random random)
        {
            bool moved = tryMove();
            string result = unit.PerformMove("вперед", moved);

            if (random.Next(100) < HitChancePercent)
            {
                unit.State = new OutOfBattleState();
                result += " -> ПОВТОРНЕ ВЛУЧЕННЯ! Стан: Вийшов з бою";
            }

            return result;
        }

        public string HandleBackward(IUnit unit, Func<bool> tryMove)
        {
            bool moved = tryMove();
            string result = unit.PerformMove("назад", moved);

            unit.State = new HealthyState();
            result += " -> ВІДНОВЛЕННЯ! Стан: Здоровий";

            return result;
        }

        public string HandleFight(IUnit unit, Random random)
        {
            string result = unit.PerformAttack();

            if (random.Next(100) < HitChancePercent)
            {
                unit.State = new OutOfBattleState();
                result += " -> ПОВТОРНЕ ВЛУЧЕННЯ! Стан: Вийшов з бою";
            }

            return result;
        }
    }

    public class OutOfBattleState : IUnitState
    {
        public string StateName => "Вийшов з бою";
        public bool IsOutOfBattle => true;

        public string HandleForward(IUnit unit, Func<bool> tryMove, Random random) =>
            $"[{unit.TypeName} #{unit.Id}] вийшов з бою — не може йти вперед.";

        public string HandleBackward(IUnit unit, Func<bool> tryMove) =>
            $"[{unit.TypeName} #{unit.Id}] вийшов з бою — не може відступити чи відновитись.";

        public string HandleFight(IUnit unit, Random random) =>
            $"[{unit.TypeName} #{unit.Id}] вийшов з бою — не може битися.";
    }
}
