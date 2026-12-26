<?xml version="1.0" encoding="utf-8"?>
<mdscript name="Nopileos_Resource_Reset" xmlns:xsi="http://w3.org" xsi:noNamespaceSchemaLocation="md.xsd">
  <cues>
    <cue name="Inject_Nopileos_Extreme_Resources" version="1">
      <conditions>
        <event_game_loaded />
      </conditions>
      <actions>
        <find_sector name="$NopileosII" macro="macro.cluster_04_sector001_macro" />
        <do_if value="$NopileosII.exists">
          <do_all exact="4">
            <create_resource_area sector="$NopileosII" yieldname="'sphere_huge_ore_extreme_extreme'" />
            <create_resource_area sector="$NopileosII" yieldname="'sphere_huge_silicon_extreme_extreme'" />
            <create_resource_area sector="$NopileosII" yieldname="'sphere_huge_ice_extreme_extreme'" />
            <create_resource_area sector="$NopileosII" yieldname="'sphere_huge_methane_extreme_extreme'" />
            <create_resource_area sector="$NopileosII" yieldname="'sphere_huge_helium_extreme_extreme'" />
            <create_resource_area sector="$NopileosII" yieldname="'sphere_huge_hydrogen_extreme_extreme'" />
          </do_all>
        </do_if>
      </actions>
    </cue>
  </cues>
</mdscript>