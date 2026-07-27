using CoreClassLibrary.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace CoreClassLibrary.Services
{
    internal interface IStatistikyService
    {
        List<StatistikaModeluDto> NactiVikendoveProdeje();
    }
}
