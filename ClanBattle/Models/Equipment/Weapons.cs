using System;
using System.Collections.Generic;
using System.Text;
using ClanBattle.Models.Interfaces;

namespace ClanBattle.Models.Equipment
{
    public class Sword : IWeapons
    {
        public string Name => "Меч";
        public int Damage => 25;
        public string Attack() => "рубає мечем у ближньому бою";
    }

    public class Bow : IWeapons
    {
        public string Name => "Лук";
        public int Damage => 20;
        public string Attack() => "стріляє з лука на велику відстань";
    }

    public class Axe : IWeapons
    {
        public string Name => "Сокира";
        public int Damage => 30;
        public string Attack() => "завдає потужного удару сокирою";
    }
}
