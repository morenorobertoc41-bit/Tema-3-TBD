
import { Elysia, t } from "elysia";
import { prisma } from "./prisma";

const datosEstudiante = t.Object({
  matricula: t.String({ minLength: 1 }),
  nombre: t.String({ minLength: 1 }),
  apellidos: t.String({ minLength: 1 }),
  carrera: t.String({ minLength: 1 }),
  correo: t.String({ format: "email" }),
});

const app = new Elysia()

  // RUTA PRINCIPAL
  .get("/", () => {
    return { mensaje: "API de Estudiantes funcionando" };
  })

  // GET - CONSULTAR TODOS LOS ESTUDIANTES
  .get("/estudiantes", async () => {
    return await prisma.estudiante.findMany();
  })

  // GET - CONSULTAR ESTUDIANTE POR ID
  
  // GET - CONSULTAR ESTUDIANTE POR ID
  .get("/estudiantes/:id", async ({ params, set }) => {
    const id = Number(params.id);

    if (!Number.isSafeInteger(id) || id <= 0) {
      set.status = 400;
      return { mensaje: "ID no válido" };
    }

    const estudiante = await prisma.estudiante.findUnique({
      where: { id },
    });

    if (!estudiante) {
      set.status = 404;
      return { mensaje: "Estudiante no encontrado" };
    }

    return estudiante;
  })


  // POST - REGISTRAR ESTUDIANTE
  .post(
    "/estudiantes",
    async ({ body, set }) => {
      const existente = await prisma.estudiante.findFirst({
        where: {
          OR: [
            { matricula: body.matricula },
            { correo: body.correo },
          ],
        },
      });

      if (existente) {
        set.status = 409;
        return { mensaje: "Matrícula o correo ya registrado" };
      }

      const estudiante = await prisma.estudiante.create({
        data: body,
      });

      set.status = 201;
      return estudiante;
    },
    {
      body: datosEstudiante,
    }
  )

  // PUT - ACTUALIZAR ESTUDIANTE
  
  // PUT - ACTUALIZAR ESTUDIANTE
  .put(
    "/estudiantes/:id",
    async ({ params, body, set }) => {
      const id = Number(params.id);

      if (!Number.isSafeInteger(id) || id <= 0) {
        set.status = 400;
        return { mensaje: "ID no válido" };
      }

      const existente = await prisma.estudiante.findUnique({
        where: { id },
      });

      if (!existente) {
        set.status = 404;
        return { mensaje: "Estudiante no encontrado" };
      }

      const duplicado = await prisma.estudiante.findFirst({
        where: {
          id: { not: id },
          OR: [
            { matricula: body.matricula },
            { correo: body.correo },
          ],
        },
      });

      if (duplicado) {
        set.status = 409;
        return { mensaje: "Matrícula o correo ya registrado" };
      }

      const actualizado = await prisma.estudiante.update({
        where: { id },
        data: body,
      });

      return actualizado;
    },
    {
      body: datosEstudiante,
    }
  )


  // DELETE - ELIMINAR ESTUDIANTE
  
  // DELETE - ELIMINAR ESTUDIANTE
  .delete("/estudiantes/:id", async ({ params, set }) => {
    const id = Number(params.id);

    // Validar que el ID sea correcto
    if (!Number.isSafeInteger(id) || id <= 0) {
      set.status = 400;
      return { mensaje: "ID no válido" };
    }

    // Verificar si el estudiante existe
    const existente = await prisma.estudiante.findUnique({
      where: { id },
    });

    if (!existente) {
      set.status = 404;
      return { mensaje: "Estudiante no encontrado" };
    }

    // Eliminar el estudiante
    await prisma.estudiante.delete({
      where: { id },
    });

    return {
      mensaje: "Estudiante eliminado correctamente",
    };
  })


  .listen(3000);

console.log(
  `API funcionando en http://localhost:${app.server?.port}`
);
