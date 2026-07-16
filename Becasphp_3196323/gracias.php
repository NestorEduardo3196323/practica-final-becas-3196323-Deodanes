<?php
require_once __DIR__ . '/conexion.php';
require_once __DIR__ . '/funciones.php';

$id = filter_input(INPUT_GET, 'id', FILTER_VALIDATE_INT);
$aspirante = null;

if ($id) {
    try {
        $pdo = conectarBD();
        $stmt = $pdo->prepare(
            'SELECT a.id_aspirante, a.nombres, a.apellidos, a.dui,
                    t.nombre AS tipo, t.monto_mensual
             FROM aspirantes a
             JOIN tipos_beca t ON a.id_tipo = t.id_tipo
             WHERE a.id_aspirante = :id'
        );
        $stmt->execute([':id' => $id]);
        $aspirante = $stmt->fetch();
    } catch (PDOException $ex) {
        $aspirante = null;
    }
}
?>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Inscripcion recibida - Beca Joven Lourdes</title>
    <link rel="stylesheet" href="assets/style.css">
</head>
<body>
<div class="contenedor">
    <div class="cuerpo gracias">
        <?php if ($aspirante): ?>
            <div class="check">&#10003;</div>
            <h1>Inscripcion recibida</h1>
            <p>Tu solicitud a la Beca Joven Lourdes fue registrada correctamente.</p>
            <div class="id-grande">Numero de inscripcion: <?= (int) $aspirante['id_aspirante'] ?></div>
            <div class="resumen">
                <div class="linea"><span class="etq">Aspirante</span><span class="val"><?= e($aspirante['nombres'] . ' ' . $aspirante['apellidos']) ?></span></div>
                <div class="linea"><span class="etq">DUI</span><span class="val"><?= e($aspirante['dui']) ?></span></div>
                <div class="linea"><span class="etq">Tipo de beca</span><span class="val"><?= e($aspirante['tipo']) ?> ($<?= e(number_format((float) $aspirante['monto_mensual'], 0)) ?>/mes)</span></div>
            </div>
            <a class="volver" href="inscripcion.php">Registrar otra inscripcion</a>
        <?php else: ?>
            <div class="check">!</div>
            <h1>Inscripcion no encontrada</h1>
            <p>No pudimos encontrar el registro solicitado. Puede que el enlace no sea valido.</p>
            <a class="volver" href="inscripcion.php">Volver al formulario</a>
        <?php endif; ?>
    </div>
</div>
</body>
</html>
