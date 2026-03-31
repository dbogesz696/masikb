using System;
using GameStore.DTOS;
using GameStore.Entities;

namespace GameStore.Mapping;

public static class ugyfelekMapping
{
    public static Ugyfelek ToEntity(this CreateUgyfelekDto ugyfelek)
    {
        return new Ugyfelek()     
        {
            Nev = ugyfelek.Nev,
            Telefonszam = ugyfelek.Telefonszam,
        };
    }   

     public static Ugyfelek ToEntity(this UpdateUgyfelekDto ugyfelek, int id)
    {
           return new Ugyfelek()
        {
            Id = ugyfelek.Id,
            Nev = ugyfelek.Nev,
            Telefonszam = ugyfelek.Telefonszam,
        };
    } 
     public static UgyfelekDetailsDto ToUgyfelekDetailsDto(this Ugyfelek ugyfelek)
    {
        return  new(
                ugyfelek.Id,
                ugyfelek.Nev,
                ugyfelek.Telefonszam
            );
    }
}
