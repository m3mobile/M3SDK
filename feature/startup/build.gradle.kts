plugins {
    alias(libs.plugins.sdk.common)
}

dependencies {
    testImplementation(libs.junit)
    testImplementation("org.robolectric:robolectric:4.16")
}

// Robolectric runs on the build JDK while the SDK continues to target Java 8.
tasks.withType<Test>().configureEach {
    javaLauncher.set(javaToolchains.launcherFor {
        languageVersion.set(JavaLanguageVersion.of(17))
    })
}
