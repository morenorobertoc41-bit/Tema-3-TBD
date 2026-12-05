-- CreateTable
CREATE TABLE "Estudiantes" (
    "id" SERIAL NOT NULL,
    "matricula" TEXT NOT NULL,
    "nombre" TEXT NOT NULL,
    "apellidos" TEXT NOT NULL,
    "carrera" TEXT NOT NULL,
    "correo" TEXT NOT NULL,
    "fechaRegistro" TIMESTAMP(3) NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT "Estudiantes_pkey" PRIMARY KEY ("id")
);

-- CreateIndex
CREATE UNIQUE INDEX "Estudiantes_matricula_key" ON "Estudiantes"("matricula");

-- CreateIndex
CREATE UNIQUE INDEX "Estudiantes_correo_key" ON "Estudiantes"("correo");
