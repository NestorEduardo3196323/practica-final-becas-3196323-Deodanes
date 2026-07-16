<?php
require_once __DIR__ . '/conexion.php';
require_once __DIR__ . '/funciones.php';

$errores = [];
$datos = [
    'dui' => '', 'nombres' => '', 'apellidos' => '', 'fecha_nacimiento' => '',
    'sexo' => '', 'telefono' => '', 'correo' => '', 'institucion_estudio' => '',
    'promedio' => '', 'ingreso_familiar' => '', 'id_tipo' => '',
];

try {
    $pdo = conectarBD();
    $tipos = $pdo->query(
        'SELECT id_tipo, nombre, monto_mensual FROM tipos_beca WHERE activo = 1 ORDER BY id_tipo'
    )->fetchAll();
} catch (PDOException $ex) {
    http_response_code(500);
    exit('No se pudo conectar con la base de datos. Revise la configuracion en conexion.php.');
}

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    foreach ($datos as $campo => $_valor) {
        $datos[$campo] = trim($_POST[$campo] ?? '');
    }

    if ($datos['dui'] === '') {
        $errores['dui'] = 'El DUI es obligatorio.';
    } elseif (!duiValido($datos['dui'])) {
        $errores['dui'] = 'DUI invalido. Formato 00000000-0 y digito verificador.';
    }

    if ($datos['nombres'] === '') {
        $errores['nombres'] = 'Los nombres son obligatorios.';
    } elseif (mb_strlen($datos['nombres']) > 60 || !soloLetras($datos['nombres'])) {
        $errores['nombres'] = 'Solo letras y espacios (maximo 60).';
    }

    if ($datos['apellidos'] === '') {
        $errores['apellidos'] = 'Los apellidos son obligatorios.';
    } elseif (mb_strlen($datos['apellidos']) > 60 || !soloLetras($datos['apellidos'])) {
        $errores['apellidos'] = 'Solo letras y espacios (maximo 60).';
    }

    if ($datos['fecha_nacimiento'] === '') {
        $errores['fecha_nacimiento'] = 'La fecha de nacimiento es obligatoria.';
    } else {
        $edad = calcularEdad($datos['fecha_nacimiento']);
        if ($edad === null) {
            $errores['fecha_nacimiento'] = 'La fecha no es valida.';
        } elseif ($edad < 15 || $edad > 30) {
            $errores['fecha_nacimiento'] = 'La edad debe estar entre 15 y 30 anios (calculada: ' . $edad . ').';
        }
    }

    if (!in_array($datos['sexo'], ['F', 'M'], true)) {
        $errores['sexo'] = 'Seleccione el sexo.';
    }

    if ($datos['telefono'] === '') {
        $errores['telefono'] = 'El telefono es obligatorio.';
    } elseif (!telefonoValido($datos['telefono'])) {
        $errores['telefono'] = 'Telefono invalido. Inicia con 6 o 7, formato 0000-0000.';
    }

    if ($datos['correo'] !== '' && !filter_var($datos['correo'], FILTER_VALIDATE_EMAIL)) {
        $errores['correo'] = 'El correo electronico no es valido.';
    }

    $largoInst = mb_strlen($datos['institucion_estudio']);
    if ($datos['institucion_estudio'] === '') {
        $errores['institucion_estudio'] = 'La institucion es obligatoria.';
    } elseif ($largoInst < 5 || $largoInst > 100) {
        $errores['institucion_estudio'] = 'Debe tener entre 5 y 100 caracteres.';
    }

    $promedio = aDecimal($datos['promedio']);
    if ($datos['promedio'] === '') {
        $errores['promedio'] = 'El promedio es obligatorio.';
    } elseif ($promedio === false || $promedio < 6 || $promedio > 10) {
        $errores['promedio'] = 'Debe ser un numero entre 6.00 y 10.00.';
    }

    $ingreso = aDecimal($datos['ingreso_familiar']);
    if ($datos['ingreso_familiar'] === '') {
        $errores['ingreso_familiar'] = 'El ingreso familiar es obligatorio.';
    } elseif ($ingreso === false || $ingreso < 0 || $ingreso > 9999.99) {
        $errores['ingreso_familiar'] = 'Debe ser un numero entre 0.00 y 9999.99.';
    }

    $idTipo = filter_var($datos['id_tipo'], FILTER_VALIDATE_INT);
    $idsValidos = array_map('intval', array_column($tipos, 'id_tipo'));
    if ($idTipo === false || !in_array($idTipo, $idsValidos, true)) {
        $errores['id_tipo'] = 'Seleccione un tipo de beca valido.';
    }

    if (empty($errores)) {
        try {
            $sql = 'INSERT INTO aspirantes
                    (dui, nombres, apellidos, fecha_nacimiento, sexo, telefono, correo,
                     institucion_estudio, promedio, ingreso_familiar, id_tipo)
                    VALUES
                    (:dui, :nombres, :apellidos, :fecha_nacimiento, :sexo, :telefono, :correo,
                     :institucion_estudio, :promedio, :ingreso_familiar, :id_tipo)';
            $stmt = $pdo->prepare($sql);
            $stmt->execute([
                ':dui'                 => $datos['dui'],
                ':nombres'             => $datos['nombres'],
                ':apellidos'           => $datos['apellidos'],
                ':fecha_nacimiento'    => $datos['fecha_nacimiento'],
                ':sexo'                => $datos['sexo'],
                ':telefono'            => $datos['telefono'],
                ':correo'              => $datos['correo'] === '' ? null : $datos['correo'],
                ':institucion_estudio' => $datos['institucion_estudio'],
                ':promedio'            => $promedio,
                ':ingreso_familiar'    => $ingreso,
                ':id_tipo'             => $idTipo,
            ]);
            $nuevoId = (int) $pdo->lastInsertId();
            header('Location: gracias.php?id=' . $nuevoId);
            exit;
        } catch (PDOException $ex) {
            if ($ex->getCode() === '23000') {
                $errores['dui'] = 'Ya existe una inscripcion con ese DUI.';
            } else {
                $errores['general'] = 'Ocurrio un error al guardar la inscripcion. Intente nuevamente.';
            }
        }
    }
}

$hoy = new DateTime('today');
$maxNacimiento = (clone $hoy)->modify('-15 years')->format('Y-m-d');
$minNacimiento = (clone $hoy)->modify('-31 years')->format('Y-m-d');

function claseError(array $errores, string $campo): string
{
    return isset($errores[$campo]) ? ' error-input' : '';
}
?>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Inscripcion Beca Joven Lourdes 2026</title>
    <link rel="stylesheet" href="assets/style.css">
</head>
<body>
<div class="contenedor">
    <div class="encabezado">
        <h1>Beca Joven Lourdes 2026</h1>
        <p>Completa tus datos para inscribirte. Los campos marcados con * son obligatorios.</p>
    </div>
    <div class="cuerpo">
        <?php if (isset($errores['general'])): ?>
            <div class="alerta error"><?= e($errores['general']) ?></div>
        <?php elseif (!empty($errores)): ?>
            <div class="alerta error">Revisa los campos marcados en rojo y vuelve a enviar el formulario.</div>
        <?php endif; ?>

        <form method="post" action="inscripcion.php" novalidate>
            <div class="seccion-titulo">Datos personales</div>

            <div class="campo">
                <label for="dui">DUI <span class="req">*</span></label>
                <input type="text" id="dui" name="dui" maxlength="10"
                       pattern="\d{8}-\d" title="Formato: 00000000-0"
                       value="<?= e($datos['dui']) ?>"
                       class="<?= trim(claseError($errores, 'dui')) ?>" required>
                <div class="pista">Formato: 00000000-0</div>
                <?php if (isset($errores['dui'])): ?><div class="mensaje-error"><?= e($errores['dui']) ?></div><?php endif; ?>
            </div>

            <div class="fila dos">
                <div class="campo">
                    <label for="nombres">Nombres <span class="req">*</span></label>
                    <input type="text" id="nombres" name="nombres" maxlength="60"
                           value="<?= e($datos['nombres']) ?>"
                           class="<?= trim(claseError($errores, 'nombres')) ?>" required>
                    <?php if (isset($errores['nombres'])): ?><div class="mensaje-error"><?= e($errores['nombres']) ?></div><?php endif; ?>
                </div>
                <div class="campo">
                    <label for="apellidos">Apellidos <span class="req">*</span></label>
                    <input type="text" id="apellidos" name="apellidos" maxlength="60"
                           value="<?= e($datos['apellidos']) ?>"
                           class="<?= trim(claseError($errores, 'apellidos')) ?>" required>
                    <?php if (isset($errores['apellidos'])): ?><div class="mensaje-error"><?= e($errores['apellidos']) ?></div><?php endif; ?>
                </div>
            </div>

            <div class="fila dos">
                <div class="campo">
                    <label for="fecha_nacimiento">Fecha de nacimiento <span class="req">*</span></label>
                    <input type="date" id="fecha_nacimiento" name="fecha_nacimiento"
                           min="<?= $minNacimiento ?>" max="<?= $maxNacimiento ?>"
                           title="El aspirante debe tener entre 15 y 30 anios"
                           value="<?= e($datos['fecha_nacimiento']) ?>"
                           class="<?= trim(claseError($errores, 'fecha_nacimiento')) ?>" required>
                    <?php if (isset($errores['fecha_nacimiento'])): ?><div class="mensaje-error"><?= e($errores['fecha_nacimiento']) ?></div><?php endif; ?>
                </div>
                <div class="campo">
                    <label>Sexo <span class="req">*</span></label>
                    <div class="grupo-radio">
                        <label><input type="radio" name="sexo" value="F" <?= $datos['sexo'] === 'F' ? 'checked' : '' ?> required> Femenino</label>
                        <label><input type="radio" name="sexo" value="M" <?= $datos['sexo'] === 'M' ? 'checked' : '' ?>> Masculino</label>
                    </div>
                    <?php if (isset($errores['sexo'])): ?><div class="mensaje-error"><?= e($errores['sexo']) ?></div><?php endif; ?>
                </div>
            </div>

            <hr class="divisor">
            <div class="seccion-titulo">Contacto</div>

            <div class="fila dos">
                <div class="campo">
                    <label for="telefono">Telefono <span class="req">*</span></label>
                    <input type="tel" id="telefono" name="telefono" maxlength="9"
                           pattern="[67]\d{3}-\d{4}" title="Inicia con 6 o 7. Formato: 0000-0000"
                           value="<?= e($datos['telefono']) ?>"
                           class="<?= trim(claseError($errores, 'telefono')) ?>" required>
                    <div class="pista">Formato: 0000-0000</div>
                    <?php if (isset($errores['telefono'])): ?><div class="mensaje-error"><?= e($errores['telefono']) ?></div><?php endif; ?>
                </div>
                <div class="campo">
                    <label for="correo">Correo electronico</label>
                    <input type="email" id="correo" name="correo" maxlength="80"
                           value="<?= e($datos['correo']) ?>"
                           class="<?= trim(claseError($errores, 'correo')) ?>">
                    <div class="pista">Opcional</div>
                    <?php if (isset($errores['correo'])): ?><div class="mensaje-error"><?= e($errores['correo']) ?></div><?php endif; ?>
                </div>
            </div>

            <hr class="divisor">
            <div class="seccion-titulo">Datos academicos y economicos</div>

            <div class="campo">
                <label for="institucion_estudio">Institucion donde estudias <span class="req">*</span></label>
                <input type="text" id="institucion_estudio" name="institucion_estudio" maxlength="100"
                       value="<?= e($datos['institucion_estudio']) ?>"
                       class="<?= trim(claseError($errores, 'institucion_estudio')) ?>" required>
                <?php if (isset($errores['institucion_estudio'])): ?><div class="mensaje-error"><?= e($errores['institucion_estudio']) ?></div><?php endif; ?>
            </div>

            <div class="fila tres">
                <div class="campo">
                    <label for="promedio">Promedio <span class="req">*</span></label>
                    <input type="number" id="promedio" name="promedio" step="0.01" min="6" max="10"
                           title="Entre 6.00 y 10.00"
                           value="<?= e($datos['promedio']) ?>"
                           class="<?= trim(claseError($errores, 'promedio')) ?>" required>
                    <div class="pista">6.00 - 10.00</div>
                    <?php if (isset($errores['promedio'])): ?><div class="mensaje-error"><?= e($errores['promedio']) ?></div><?php endif; ?>
                </div>
                <div class="campo">
                    <label for="ingreso_familiar">Ingreso familiar <span class="req">*</span></label>
                    <input type="number" id="ingreso_familiar" name="ingreso_familiar" step="0.01" min="0" max="9999.99"
                           title="Ingreso mensual del grupo familiar en USD"
                           value="<?= e($datos['ingreso_familiar']) ?>"
                           class="<?= trim(claseError($errores, 'ingreso_familiar')) ?>" required>
                    <div class="pista">USD mensuales</div>
                    <?php if (isset($errores['ingreso_familiar'])): ?><div class="mensaje-error"><?= e($errores['ingreso_familiar']) ?></div><?php endif; ?>
                </div>
                <div class="campo">
                    <label for="id_tipo">Tipo de beca <span class="req">*</span></label>
                    <select id="id_tipo" name="id_tipo" class="<?= trim(claseError($errores, 'id_tipo')) ?>" required>
                        <option value="">Seleccione...</option>
                        <?php foreach ($tipos as $tipo): ?>
                            <option value="<?= (int) $tipo['id_tipo'] ?>"
                                <?= (string) $datos['id_tipo'] === (string) $tipo['id_tipo'] ? 'selected' : '' ?>>
                                <?= e($tipo['nombre']) ?> &mdash; $<?= e(number_format((float) $tipo['monto_mensual'], 0)) ?>/mes
                            </option>
                        <?php endforeach; ?>
                    </select>
                    <?php if (isset($errores['id_tipo'])): ?><div class="mensaje-error"><?= e($errores['id_tipo']) ?></div><?php endif; ?>
                </div>
            </div>

            <div class="acciones">
                <button type="reset" class="boton">Limpiar</button>
                <button type="submit" class="boton primario">Enviar inscripcion</button>
            </div>
        </form>
    </div>
</div>
</body>
</html>
