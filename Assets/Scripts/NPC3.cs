using UnityEngine;

// Juan Murillo, guia de la catedral. Usa el mismo dialogo que NPCDialogo
// (por eso NPCDialogo.cs debe seguir en el proyecto), pero con otros textos.
// Los textos se cargan solos al agregar este componente (metodo Reset).
public class NPC3 : NPC1
{
    void Reset()
    {
        nombre = "Juan Murillo";

        saludo = new[]
        {
            "¡Hola, bienvenido! Soy Juan Murillo y conozco bien la historia de esta catedral.",
            "Pregúntame lo que quieras, con gusto te cuento."
        };

        pregunta = "¿Qué te gustaría saber?";

        opciones = new[]
        {
            new OpcionDialogo
            {
                texto = "¿Quién la diseñó y cuándo se construyó?",
                respuesta = new[]
                {
                    "La nave central se empezó a construir en 1947, con el diseño del arquitecto costarricense José Francisco Zalazar.",
                    "Antes de este templo hubo uno mucho más sencillo, de 1904, con paredes de bahareque y techo de madera y teja."
                }
            },
            new OpcionDialogo
            {
                texto = "¿Por qué se llama San Pedro Apóstol?",
                respuesta = new[]
                {
                    "San Pedro es el santo patrono de la ciudad, que se fundó en 1536.",
                    "Su día es el 29 de junio, y en su honor se celebra cada año la Feria Juniana, la gran fiesta patronal de Honduras."
                }
            },
            new OpcionDialogo
            {
                texto = "¿Qué significa ser catedral metropolitana?",
                respuesta = new[]
                {
                    "La catedral es la iglesia donde tiene su sede el obispo. Nuestra diócesis nació el 2 de febrero de 1916 como vicariato apostólico.",
                    "En 2023 el papa Francisco la elevó a arquidiócesis, y por eso hoy somos catedral metropolitana."
                }
            },
            new OpcionDialogo
            {
                texto = "¿Hay algo especial dentro de la catedral?",
                respuesta = new[]
                {
                    "En un nicho se conserva la pintura de la Virgen de la Medalla Milagrosa, copatrona de la diócesis.",
                    "Y en el sótano descansa monseñor Jaime Brufau, el obispo que recibió esta catedral cuando se terminó de construir."
                }
            },
            new OpcionDialogo
            {
                texto = "¿Dónde está ubicada?",
                respuesta = new[]
                {
                    "Estamos en el corazón de San Pedro Sula, en el barrio El Centro, junto al Parque Central.",
                    "Ocupamos la cuadra entre la 2 y la 3 avenida suroeste."
                }
            }
        };

        textoDespedida = "Gracias, hasta luego";
        despedida = new[]
        {
            "Fue un gusto. Vuelve cuando quieras, que esta catedral siempre tiene algo más que contar."
        };
    }
}