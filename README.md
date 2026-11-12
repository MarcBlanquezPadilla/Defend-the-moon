# Estacio de Defensa Espacial (Meta XR)

Joc de defensa en Realitat Virtual i Mixta desenvolupat amb el Meta XR SDK per a Meta Quest. 

L'objectiu es defensar una estacio orbital equipada amb 4 torretes situades als quatre punts cardinals. Els enemics ataquen des de diferents direccions, obligant-te a moure't per la instal·lacio, gestionar l'escalfament de les armes i protegir la salut de la base durant 4 onades consecutives.

---

## Com es juga

- **Mou-te per la nau**: Fes servir el teletransport per moure't rapidament d'una torreta a una altra segons per on ataquin els robots.
- **Opera les torretes**: Agafa el joystick de cada taula amb la ma virtual per orientar el cano i prem el gallet per obrir foc.
- **Controla la calor**: Si dispares massa seguit, el cano es bloquejara per sobreescalfament i hauras d'esperar uns segons que es refredi.
- **Inicia les onades**: Prem el boto fisic 3D de la taula de control per arrencar cada ronda.
- **Victoria o Derrota**: Si elimines els atacants de les 4 onades, salves la base i guanyes. Si els robots arriben a la instal·lacio i et deixen sense vida, la partida s'acaba. Pots reiniciar pitjant el boto de qualsevol taula.

---

## Building Blocks de Meta XR integrats

- **Passthrough (Realitat Mixta)**: Integra l'estacio espacial amb el teu entorn real.
- **Locomotion (Teleportation)**: Desplaçament suau i comode amb raig per evitar qualsevol sensacio de mareig.
- **Poke Interaction**: Botons 3D a les taules que pots premer directament amb el dit.
- **Grab Interaction**: Agafada natural per controlar la palanca de punteria de la torreta.
- **Haptics**: Vibracio tactil als comandaments Touch en disparar per notar el retroces de cada tret.
- **Text-to-Speech (TTS Agent)**: Un narrador per veu que t'alerta en temps real quan comença un atac o quan la torreta s'esta escalfant massa.

---

## So i Interficie

- **Audio dinamic**: Musica de fons, trets espacialitzats a la posicio de cada cano, alarma d'onades, teletransport i passes procedurals que sonen al teu ritme quan camines.
- **Pantalles holografiques**: Cada torreta te la seva pantalla amb la ronda actual, els enemics vius, la temperatura de l'arma i la vida de la base. Durant el combat el vidre es manté net per no tapar-te la visio dels enemics.

---

## Requisits

- Unity 2022.3 LTS o superior.
- Meta Quest 2, 3 o Pro (Standalone Android o Quest Link).
- Meta XR Core SDK i Meta XR Interaction SDK (OpenXR).
