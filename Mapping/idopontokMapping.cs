using System;
using GameStore.DTOS;
using GameStore.Entities;

namespace GameStore.Mapping;

public static class idopontokMapping
{
    public static idopontok ToEntity(this CreateIdopontokDto idopontok)
    {
        return new idopontok()
        {
            id_idopontok = idopontok.id_idopontok,
            id_massage = idopontok.id_massage,
            id_ugyfelek = idopontok.id_ugyfelek,
            idopont = idopontok.idopont
        };
    }   

     public static idopontok ToEntity(this UpdateIdopontokDto idopontok, int id)
    {
        return new idopontok()
        {   
            id_idopontok = idopontok.id_idopontok,
            id_massage = idopontok.id_massage,
            id_ugyfelek = idopontok.id_ugyfelek,
            idopont = idopontok.idopont
        };
    } 
     public static IdopontokDetalsDto ToIdopontokDetalsDto(this idopontok idopontok)
    {
        return  new(
                idopontok.id_idopontok,
                idopontok.id_massage,
                idopontok.id_ugyfelek,
                idopontok.idopont
            );
    }
}

