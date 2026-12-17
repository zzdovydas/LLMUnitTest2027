using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_491
{
    public int TypeOfVehicle(int _entry, int _exit, int[] _width)
            {
                int _type = 3; // We put the largest vehicle as the default
                int _cycle = _entry;
    
                while (_cycle <= _exit)
                {
                    if (_width[_cycle] < _type) // if a the current width is smaller than the current type of vehicle, then it is illegal to use that vehicle in that route 
                    {
                        _type = _width[_cycle];
                    }
                    _cycle++;
                }
    
                return _type;
            }
}