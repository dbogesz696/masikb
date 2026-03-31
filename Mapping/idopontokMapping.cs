using GameStore.DTOS;
using GameStore.Entities;

namespace GameStore.Mapping;

public static class idopontokMapping
{
    public static Idopontok ToEntity(this CreateIdopontokDto idopontok)
    {
        return new Idopontok()
        {
            Id_massage = idopontok.Id_massage,
            Id_ugyfelek = idopontok.Id_ugyfelek,
            MassaageIdopont = idopontok.MassaageIdopont
        };
    }   

     public static Idopontok ToEntity(this UpdateIdopontokDto idopontok, int id)
    {
        return new Idopontok()
        {   
            Id = id,
            Id_massage = idopontok.Id_massage,
            Id_ugyfelek = idopontok.Id_ugyfelek,
            MassaageIdopont = idopontok.MassaageIdopont
        };
    } 
     public static IdopontokDetalsDto ToIdopontokDetalsDto(this Idopontok idopontok)
    {
        return  new(
                idopontok.Id,
                idopontok.Id_massage,
                idopontok.Id_ugyfelek,
                idopontok.MassaageIdopont
            );
    }
}

