# Activitat 2: Meta XR Building Blocks - Estacio de Defensa Espacial

Projecte de Realitat Virtual i Mixta desenvolupat en Unity per a Meta Quest utilitzant el Meta XR SDK (Interaction SDK, Building Blocks i Core SDK).

L'experiencia situa el jugador a l'interior d'una estacio orbital equipada amb 4 torretes de defensa orientades cap als 4 punts cardinals (Nord, Sud, Est i Oest). L'objectiu es defensar la instal·lacio d'onades consecutives de robots invasors gestionant la mobilitat, el sobreescalfament dels canons i la salut de la base.

---

## 1. Caracteristiques Principals i Bucle de Joc

- **Mecanica Multi-Torreta**: Cada onada s'origina en un sector cardinal diferent, obligant el jugador a deslligar-se del punt actual, desplaçar-se cap a la torreta corresponent i gestionar la defensa perimetral.
- **Gestio de Sobreescalfament (Overheat)**: Disparar de manera continuada augmenta la temperatura del cano. Si s'arriba al limit maxim, la torreta es bloqueja temporalment fins que es refreda per sota del llindar de seguretat.
- **Salut de la Base**: Els enemics avancen cap a l'estacio. Si aconsegueixen contactar amb la infraestructura central, infligeixen dany directament a la salut global de la base.
- **Condicions de Victoria i Derrota**:
  - **Victoria**: Superar amb exit les 4 onades eliminant tots els atacants sense que la base sigui destruida.
  - **Derrota**: Si la salut de la base arriba a zero, la partida finalitza immediatament, s'aturen les corrutines de generacio d'enemics i es neutralitzen les unitats restants.
- **Mecanisme de Reinici (Reset)**: En finalitzar la partida (victoria o derrota), el jugador pot reiniciar l'estacio pitjant el boto fisic de qualsevol de les consoles de control.

---

## 2. Meta XR Building Blocks i Caracteristiques XR

El projecte fa un us intensiu dels Building Blocks oficials de Meta XR:

1. **Meta XR Core & Passthrough**:
   - Configuracio de l'entorn de realitat mixta per permetre la visualitzacio de l'entorn real combinat amb la nau virtual.
2. **Interaction SDK - Locomotion (Teleportation)**:
   - Sistema de teletransportacio per raig que permet desplaçar-se comodament per l'estacio sense provocar cinetosi (motion sickness).
3. **Interaction SDK - Poke Interaction**:
   - Botons 3D enfonsables a les taules de control amb resposta visual i tactil.
4. **Interaction SDK - Grab / Joystick**:
   - Manipulacio directa de la palanca de control de la torreta mitjançant agafada natural de les mans virtuals.
5. **Haptics (Resposta Hàptica)**:
   - Integracio de vibracions d'alta fidelitat als comandaments Meta Quest Touch en cada tret per simular el retroces de l'artilleria.
6. **Voice / Text-to-Speech (TTS Agent)**:
   - Sistema de narrador per veu sintetica que adverteix en temps real d'esdeveniments com l'inici d'onades o el sobreescalfament critic.

---

## 3. Disseny Sonor (Audio Manager)

El sistema d'audio esta centralitzat a traves del script `AudioManager.cs`, el qual s'executa com a singleton persistent i gestiona tots els recursos de so ubicats a `Assets/SFX/`:

- **Musica Ambiental (`background.wav`)**: Bucle continu que ambienta la nau amb un volum calibrat per no emmascarar alertes sonores.
- **Tret de Torreta (`turret_shot.wav`)**: Efecte de dispar espacialitzat a la posicio exacta de cada cano.
- **Alarma d'Inici d'Onada (`starting_wave.wav`)**: Senyal sonor d'alta prioritat que s'activa quan comença l'atac d'un nou quadrant.
- **Pulsacio de Boto (`button_pressed.wav`)**: Resposta acustica mecanica que confirma l'activacio dels botons fisics d'inici.
- **Passes Procedurals (`footsteps.wav`)**: Sistema que mesura el desplaçament real del jugador en el pla horitzontal i reprodueix passos de manera ritmica en caminar, aplicant una variacio aleatoria de to (pitch) entre 0.92 i 1.08 per evitar monotonia.
- **Teletransport (`teleport.wav`)**: So d'activacio associat al desplaçament instantani, filtrant salts bruscos perque no es confonguin amb passes a peu.

---

## 4. Interficie d'Usuari en Espai Virtual (World-Space UI)

A cada estacio de treball hi ha una pantalla holografica World-Space sincronitzada que proporciona informacio sense trencar la immersio:

- **Indicador d'Estat Superior**: Mostra la ronda actual i el nombre d'enemics vius (`WAVE X/4 | ENEMIES: Y`).
- **Neteja del Camp de Visio**: Durant el combat actiu, el text central de la pantalla es buida completament perque el jugador tingui visibilitat neta de l'exterior a traves del vidre.
- **Barra d'Escalfament**: Indicador visual que transita del cian al taronja i vermell segons el nivell de calor del cano.
- **Barra de Salut de la Base**: Indicador sincronitzat en temps real entre totes les torretes que adverteix de la integritat del recinte.
- **Alertes Finals**: Missatges d'alt contrast per a `VICTORY! BASE DEFENDED` (en verd) o `GAME OVER / BASE DESTROYED` (en vermell).

---

## 5. Controls en Realitat Virtual (Meta Quest Touch Controllers)

- **Locomocio**: Apuntar amb el controlador i utilitzar el raig de teletransportacio sobre les zones transitables de l'estacio.
- **Control de la Torreta**: Agafar la palanca central (joystick) amb la ma virtual mitjançant el gallet o grip per orientar el gir horitzontal i la inclinacio vertical.
- **Dispar**: Premer el gallet principal mentre s'esta agafant la palanca de control de la torreta.
- **Interaccio amb la Consola**: Premer directament amb el dit o la ma virtual els botons 3D per iniciar les onades o reiniciar l'estacio.

---

## 6. Estructura de Scripts Principals

- `AudioManager.cs`: Gestor centralitzat d'audio 2D i 3D, reproduccio de musica i efectes sonors.
- `PlayerFootsteps.cs`: Seguiment cinematic de la camera per generar passes procedurals i detectar teletransports.
- `WaveSpawner.cs`: Controlador principal del bucle de joc, zones de spawn, rotacio d'objectius, comptador de rondes i resolucio de victoria/derrota.
- `BaseHealth.cs`: Control de la integritat estructural de la base i propagacio de dany a la interficie.
- `GunController.cs`: Logica de rotacio del cano, cadencia de tir, generacio d'escalfament i refredament.
- `Canon.cs`: Tret balistic basat en Raycast, aplicacio de dany a l'enemic, generacio de traçadors i particules d'impacte.
- `TurretStick.cs`: Interficie entre la palanca d'interaccio VR i el controlador d'artilleria.
- `BotonHundible.cs`: Comportament fisic i animacio d'enfonsament del boto de llançament d'onada.
- `TurretUIManager.cs`: Actualitzacio de pantalles World-Space, barres de progressio i missatges d'estat.
- `EnemyController.cs`: Comportament d'intel·ligencia artificial amb NavMeshAgent, deteccio d'impactes i dany a la base.
- `PoolManager.cs`: Sistema de reutilitzacio d'objectes (Object Pooling) per a particules, impactes i projectils per optimitzar la taxa de fotogrames.

---

## 7. Requisits Tecnics

- **Motor**: Unity 2022.3 LTS o superior.
- **Target Platform**: Android (Meta Quest 2, Meta Quest 3, Meta Quest Pro).
- **XR Plugin Management**: OpenXR amb Meta XR Feature Group habilitat.
- **Paquets Clau**:
  - Meta XR All-in-One SDK
  - Meta XR Core SDK
  - Meta XR Interaction SDK
