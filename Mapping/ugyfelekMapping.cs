using System;
using GameStore.DTOS;
using GameStore.Entities;

namespace GameStore.Mapping;

public static class ugyfelekMapping
{
    public static ugyfelek ToEntity(this CreateUgyfelekDto ugyfelek)
    {
        return new ugyfelek()
        {
            id_ugyfelek = ugyfelek.id_ugyfelek,
            nev = ugyfelek.nev,
            teloszam = ugyfelek.teloszam,
        };
    }   

     public static ugyfelek ToEntity(this UpdateUgyfelekDto ugyfelek, int id)
    {
           return new ugyfelek()
        {
            id_ugyfelek = ugyfelek.id_ugyfelek,
            nev = ugyfelek.nev,
            teloszam = ugyfelek.teloszam,
        };
    } 
     public static UgyfelekDetailsDto ToUgyfelekDetailsDto(this ugyfelek ugyfelek)
    {
        return  new(
                ugyfelek.id_ugyfelek,
                ugyfelek.nev,
                ugyfelek.teloszam
            );
    }
}
//l