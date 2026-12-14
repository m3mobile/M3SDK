package net.m3mobile.feature.startup.api

import android.os.Bundle
import net.m3mobile.core.RequiresStartUp

internal const val STARTUP_CONFIG_MINIMUM_VERSION = "6.10.0"

public interface StartUpConfigApi {
    /** Saves a configuration request for a subsequent apply call. */
    @RequiresStartUp(STARTUP_CONFIG_MINIMUM_VERSION)
    public fun saveStartUpConfig(setting: String, extras: Bundle)

    /** Requests execution of the saved StartUp configuration. */
    @RequiresStartUp(STARTUP_CONFIG_MINIMUM_VERSION)
    public fun applyStartUpConfig()
}
