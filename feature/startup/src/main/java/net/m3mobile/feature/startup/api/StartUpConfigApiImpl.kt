package net.m3mobile.feature.startup.api

import android.content.Context
import android.os.Bundle
import net.m3mobile.core.inspection.InspectStartUpVersionSatisfied
import net.m3mobile.core.requester.BroadcastRequester
import net.m3mobile.feature.startup.constants.RequestAction
import net.m3mobile.feature.startup.constants.TypeKey

internal class StartUpConfigApiImpl(
    private val context: Context,
    private val minimumVersion: String = STARTUP_CONFIG_MINIMUM_VERSION,
) : StartUpConfigApi {
    private val versionInspection = InspectStartUpVersionSatisfied()

    override fun saveStartUpConfig(setting: String, extras: Bundle) {
        versionInspection.assertConfigVersion(context, "saveStartUpConfig", minimumVersion)
        ConfigRequest(context, RequestAction.CONFIG_SAVE, TypeKey.SETTING, setting, extras).request()
    }

    override fun applyStartUpConfig() {
        versionInspection.assertConfigVersion(context, "applyStartUpConfig", minimumVersion)
        ConfigRequest(context, RequestAction.CONFIG_APPLY).request()
    }

    private class ConfigRequest(
        override val context: Context,
        override val requestAction: String,
        override val typeKey: String = "",
        override val typeValue: String = "",
        override val extras: Bundle = Bundle(),
    ) : BroadcastRequester() {
        override val targetPackage: String = "com.m3.startup"
    }
}
