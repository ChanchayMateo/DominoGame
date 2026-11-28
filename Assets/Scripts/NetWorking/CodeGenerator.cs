
using UnityEngine;

public static class RoomCodeGenerator
{
    private const string Characters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string GenerateCode()
    {
        string code = "";

        for (int i = 0; i < 4; i++)
        {
            code += Characters[Random.Range(0, Characters.Length)];
        }

        return code;
    }
}
