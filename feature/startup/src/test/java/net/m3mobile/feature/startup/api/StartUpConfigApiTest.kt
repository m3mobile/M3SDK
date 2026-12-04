package net.m3mobile.feature.startup.api

import android.app.Application
import android.content.pm.PackageInfo
import android.os.Bundle
import net.m3mobile.core.UnsatisfiedVersionException
import net.m3mobile.feature.startup.params.Apn
import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Assert.assertThrows
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner
import org.robolectric.RuntimeEnvironment
import org.robolectric.Shadows.shadowOf
import org.robolectric.annotation.Config

@RunWith(RobolectricTestRunner::class)
@Config(sdk = [34], manifest = Config.NONE)
class StartUpConfigApiTest {
    private val context: Application get() = RuntimeEnvironment.getApplication()
    private val broadcasts get() = shadowOf(context).broadcastIntents

    @Test
    fun saveSendsOnlyTargetedSaveAndPreservesExtraTypesAtMinimumVersion() {
        installStartUp("8.1.2")
        val api = StartUpConfigApiImpl(context, minimumVersion = "8.1.2")
        val extras = Bundle().apply {
            putString("setting", "option")
            putInt("volume_media", 4)
            putBoolean("volume_vibrator", true)
            putString("test_text", "sample")
            putStringArray("test_array", arrayOf("a", "b"))
        }

        api.saveStartUpConfig("volume", extras)

        val request = broadcasts.single()
        assertEquals("com.android.server.startupservice.config.save", request.action)
        assertEquals("com.m3.startup", request.getPackage())
        assertEquals("volume", request.getStringExtra("setting"))
        assertEquals(4, request.getIntExtra("volume_media", -1))
        assertTrue(request.getBooleanExtra("volume_vibrator", false))
        assertEquals("sample", request.getStringExtra("test_text"))
        assertArrayEquals(arrayOf("a", "b"), request.getStringArrayExtra("test_array"))
        assertEquals("option", extras.getString("setting"))
    }

    @Test
    fun applySendsOnlyTargetedApplyWithoutExtrasAboveMinimumVersion() {
        installStartUp("8.1.3")
        val api = StartUpConfigApiImpl(context, minimumVersion = "8.1.2")

        api.applyStartUpConfig()

        val request = broadcasts.single()
        assertEquals("com.android.server.startupservice.config.apply", request.action)
        assertEquals("com.m3.startup", request.getPackage())
        assertNull(request.extras)
    }

    @Test
    fun rejectsOlderAndMissingStartUpWithoutBroadcasting() {
        val api = StartUpConfigApiImpl(context, minimumVersion = "8.1.2")
        assertThrows(UnsatisfiedVersionException::class.java) { api.applyStartUpConfig() }
        assertThrows(UnsatisfiedVersionException::class.java) { api.saveStartUpConfig("volume", Bundle()) }

        installStartUp("8.1.1")
        assertThrows(UnsatisfiedVersionException::class.java) { api.applyStartUpConfig() }
        assertThrows(UnsatisfiedVersionException::class.java) { api.saveStartUpConfig("volume", Bundle()) }
        assertTrue(broadcasts.isEmpty())
    }

    @Test
    fun rejectsBothRequestsWhileReleaseMinimumIsPending() {
        installStartUp("8.1.3")
        val api = StartUpConfigApiImpl(context)

        assertThrows(UnsatisfiedVersionException::class.java) { api.saveStartUpConfig("volume", Bundle()) }
        assertThrows(UnsatisfiedVersionException::class.java) { api.applyStartUpConfig() }
        assertTrue(broadcasts.isEmpty())
    }

    @Test
    fun legacyVolumeApnQuickTileAndResetKeepTheirOriginalActions() {
        StartUpDeviceApiImpl(context).setMediaVolume(4)
        StartUpNetworkApiImpl(context).setApn(
            Apn.builder().setName("Test").setUrl("internet").setMcc("450").setMnc("08")
                .setType("default").build()
        )
        StartUpQuickTileApiImpl(context).resetQuickTile()
        StartUpSettingApiImpl(context).resetStartUpSetting()

        assertEquals(listOf(
            "com.android.server.startupservice.config",
            "com.android.server.startupservice.config",
            "com.android.server.startupservice.config.fin",
            "com.android.server.startupservice.config",
            "com.android.server.startupservice.config.fin",
            "com.android.server.startupservice.config",
            "com.android.server.startupservice.config.fin",
        ), broadcasts.map { request -> request.action })
        assertTrue(broadcasts.all { request -> request.getPackage() == null })
    }

    private fun installStartUp(version: String) {
        shadowOf(context.packageManager).installPackage(PackageInfo().apply {
            packageName = "com.m3.startup"
            versionName = version
        })
    }
}
