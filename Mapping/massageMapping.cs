using System;
using GameStore.DTOS;
using GameStore.Entities;

namespace GameStore.Mapping;

public static class massageMapping
{
     public static MassagesDeteailsDto ToMassagesDetailsDto(this massages massages)
    {
        return  new(
                massages.id_massage,
                massages.massagetype,
                massages.price
            );
    }
}

