using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD_Project
{
    public class Compass
    {
        public Point Point { get; set; }

       
        
        public Point Rotate(Point point, Direction direction)
        {
            if(point == Point.North && direction == Direction.Right)
            {
                return Point.East;
            }

            if(point == Point.East && direction == Direction.Right)
            {
                return Point.South;
            }

            if (point == Point.South && direction == Direction.Right)
            {
                return Point.West;
            }
            

            if (point == Point.North && direction == Direction.Left)
            {
                return Point.West;
            }
            if (point == Point.West && direction == Direction.Left)
            {
                return Point.South;
            }
            if (point == Point.South && direction == Direction.Left)
            {
                return Point.East;
            }

            return Point.North;

        }
    }
}
