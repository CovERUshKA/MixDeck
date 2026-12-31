#pragma once
#include <cstddef>
#include <cstdint>

#include <BaseAudioProcessingObject.h>
#include <audioengineextensionapo.h>

namespace mixdeck {
class __declspec(uuid("4499E87F-C614-4F0C-B551-211641044D54")) MixDeckMic;

constexpr uint32_t versionTag = 0x4D445831;
constexpr uint32_t ringSize = 16384;
constexpr uint32_t sourceRate = 48000;

// Bridge protocol. The sender publishes the index after writing the audio.
// Only the fields at offsets 32-55 can be changed by this plug-in.
struct Shared {
    uint32_t magic, generation;
    uint64_t written, producerTick;
    float music, voice;
    uint64_t consumerTick;
    float peak;
    uint32_t rate;
    uint64_t mixedTick, startTick;
    float mono[ringSize];
};
static_assert(offsetof(Shared, consumerTick) == 32 && offsetof(Shared, mixedTick) == 48);
static_assert(offsetof(Shared, mono) == 64 && sizeof(Shared) == 65600);

}

