using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Movement
{
    public class Marching : IMovement
    {
        public string Name => "Стройовий марш";
        public int Speed => 5;
        public string Move() => "крокує у бойовому строю";
    }

    public class AgileRun : IMovement
    {
        public string Name => "Спритний біг";
        public int Speed => 9;
        public string Move() => "швидко та безшумно пересувається";
    }

    public class HeavyStride : IMovement
    {
        public string Name => "Важка хода";
        public int Speed => 3;
        public string Move() => "повільно, але впевнено наступає";
    }
}
