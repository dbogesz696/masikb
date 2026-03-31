using System;
using GameStore.DTOS;
using GameStore.Entities;

namespace GameStore.Mapping;

public static class massageMapping
{
     public static MassagesDeteailsDto ToMassagesDetailsDto(this Massages massages)
    {
        return  new(
                massages.Id,
                massages.MessageType,
                massages.Price
            );
    }
}

