.. _ornymg:

***************************************
Open Rails NewYear MG specific features
***************************************

**<ORNYMG only>**

.. index::
   single: ORNYMG
   single: Open Rails NewYear MG

Open Rails NewYear MG (ORNYMG) is an unofficial version of Open Rails. It is
derived from the latest official Testing release, plus some features that are
present in the Unstable release or as pull requests in the Open Rails GitHub
repository, plus a set of features that are available only in ORNYMG.

These ORNYMG features range from very simple to more complex ones.

Throughout this manual, the description of every feature that is available
only in ORNYMG, or of every standard Open Rails feature that behaves
differently in ORNYMG, starts with the string ``<ORNYMG only>`` and ends with
the string ``</ORNYMG only>`` (shown in bold). Everything outside these markers applies both
to the official Open Rails version and to ORNYMG.

Some of the features listed here may in the meantime have been included also
in the official Unstable release of Open Rails.

ORNYMG packs
============

ORNYMG is distributed in two packs:

- the standard **ORNYMG** pack;
- the **OR_NewYear_MG_WE** pack, which contains ORNYMG plus the
  :ref:`Weather Extension <weather-extension>`.

The Weather Extension is **not** present in the standard ORNYMG pack. It is
present only in the OR_NewYear_MG_WE pack.

Summary of ORNYMG specific features
===================================

User interface and options
--------------------------

- An :ref:`ORNYMG Only <options-ornymg>` tab in the Options window, which
  groups all the options available only in ORNYMG.
- A :ref:`Watchdog <options-ornymg-watchdog>` option to enable or disable
  the watchdog.
- A :ref:`Run at 32 bit on Win64 <options-ornymg-32bit>` option, which uses
  less memory and is recommended for computers with 4 GB of RAM.
- A :ref:`Save commands for replay <options-ornymg-save-commands>` option,
  which can be unchecked to reduce the time needed to save long activities.
- An :ref:`Apply Bloom <options-ornymg-bloom>` option, which can be unchecked
  to increase the frame rate on slower computers.
- An :ref:`Extended Performance Dump <options-ornymg-extended-dump>` option.
- :ref:`Wind variability and max wind speed <options-ornymg-wind>` sliders.
- Scrolling of the :ref:`extended HUD <driving-hud-scroll>` pages that don't
  fit in the screen (by mbm_OR).
- When a car is selected in the F9 Train Car Operations window, its line in
  the :ref:`extended brake HUD <driving-hud-brake>` is highlighted in yellow
  (by mbm_OR).
- The Consist field in the
  :ref:`Dispatcher Information HUD <driving-hud-dispatcher>` is 15
  characters wide.

Driving and operation
---------------------

- Commands to :ref:`selectively throw facing or trailing switches
  <driving-switch-facing-trailing>`.
- The camera can :ref:`follow detached wagons <driving-follow-cut-cars>`
  in hump yard operation.
- Improved :ref:`distance management in the road car camera
  <driving-roadcar-camera>` (``<Shift+4>``).
- Pantograph commands and animations are swapped when the player is in the
  rear cab.
- :ref:`Pantograph management for steam locomotives <ornymg-steam-panto>`
  has been re-instated.
- The intensity of the driver's head motion in 3D cabs can be
  :ref:`changed at runtime <cabs-head-motion-intensity>` with ``<Alt+V>``.
- The Polach adhesion algorithm is
  :ref:`disabled <physics-adhesion-polach-ornymg>`.

Timetable mode
--------------

- :ref:`Watch Mode <timetable-watch-mode>`, to watch the trains of a
  timetable without driving any of them.
- :ref:`Power related qualifiers <timetable-power-qualifiers>` (by roeter).
- Doors of AI trains open and close at station stops
  (see :ref:`Open/close doors on AI trains <options-open-doors-ai>`).

Content
-------

- The :ref:`track gauge can be changed <features-route-change-track-gauge>`
  over the whole route.
- Tentative support for :ref:`Rain textures <features-route-rain-textures>`.
- Cabview controls :ref:`ORTS_ODOMETER_UP and ORTS_ODOMETER_DOWN
  <cabs-odometer-up-down>`.
- :ref:`Precision and UpdateTime <cabs-speedometer-precision>` for
  SPEEDOMETER and other digital cabview controls.
- ``ORTSAirBrakeMainResVolume`` is
  :ref:`accepted as a .eng file token <ornymg-main-res-volume>`.
- :ref:`Invalid values of TrainPipeLeakRate and auxiliary reservoir volume
  <ornymg-brake-corrections>` are conditionally corrected.
- The ``Locomotive()`` :ref:`TCS script hook <ornymg-tcs-locomotive>` has
  been kept.
- The .fx :ref:`shader files can be modified and compiled
  <ornymg-shaders>`.
- Removed restrictions in use of textures in formats other than .ace and .dds present 
  in the official OR version.


Multiplayer
-----------

- Any change of the on/off state of a diesel engine, and therefore of its
  sound, is :ref:`broadcast <multiplayer-diesel-sound>` to the other players.

Environment and graphics
------------------------

- The maximum fog distance is 300 km.
- Reduced flickering of transfers seen at short distance.

Sound
-----

- Increased volume level of the horn sound of remote trains.

Performance and stability
-------------------------

- Signal script parser (by perpetualKid), which reduces the CPU time needed
  for signal management.

.. _ornymg-steam-panto:

Pantographs on steam locomotives
================================

Standard Open Rails no longer manages pantographs on steam locomotives.
ORNYMG re-instates this, so steam locomotives that have pantograph
animations (for example steam locomotives fitted with an electric boiler
heater, or fictitious models) can raise and lower their pantographs with the
standard pantograph commands (``<P>``, ``<Shift+P>``).

.. _ornymg-main-res-volume:

ORTSAirBrakeMainResVolume token
===============================

.. index::
   single: ORTSAirBrakeMainResVolume

ORNYMG accepts ``ORTSAirBrakeMainResVolume`` in the ``Engine`` section of
.eng files, as an alternative name of the main reservoir volume token. This
token is used by some rolling stock, e.g. in some TrainSimulations routes.

.. _ornymg-brake-corrections:

Conditional correction of brake parameters
==========================================

ORNYMG conditionally corrects invalid values of ``TrainPipeLeakRate`` and
of the auxiliary reservoir volume found in .eng and .wag files, so that
trains with such values can still release their brakes. See also the
:ref:`Correct questionable braking parameters <options-correct-braking>`
option.

.. _ornymg-tcs-locomotive:

Locomotive() TCS script hook
============================

ORNYMG keeps the ``Locomotive()`` hook in TCS scripts, which returns the
locomotive object to which the script is attached. This hook has been
removed from the official version, so scripts using it work only in
ORNYMG.

.. _ornymg-shaders:

Modifying and compiling shaders
===============================

In ORNYMG the .fx shader files can be modified and recompiled, see the
`related discussion in Elvas Tower
<http://www.elvastower.com/forums/index.php?/topic/36968-mgfxwhywhen-nov-2022what-does-a-user-do-now/page__view__findpost__p__295571>`__.

**</ORNYMG only>**
