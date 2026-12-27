#pragma once
#include <mfapi.h>

// Runtime configuration the app sends (via IMFVirtualCamera attributes, read in
// VCamMediaSource::SetupCameraSettings) and the Frame Server applies to its
// streams. Geometry and display options only: the app (RTCamNative) decodes the
// stream with FFmpeg and pushes NV12 frames through the frame shared memory
// (Shared/VCamFrameChannel.h), so the Frame Server never knows the source URL.
struct CameraSessionConfig
{
	UINT32 width = 0;
	UINT32 height = 0;
	UINT32 fpsNum = 30;
	UINT32 fpsDen = 1;
	GUID format = MFVideoFormat_NV12;
	UINT32 overlay = 0; // diagnostic frame-counter overlay (0 = off, 1 = on)
	wchar_t offlineImagePath[520] = {}; // user's offline image (MF_VCAM_OFFLINE_IMAGE); empty = default frame
};

// Passed from VCamMediaSource to each MediaStream so a stream can (re)build its
// descriptor from the current config.
struct StreamRuntimeContext
{
	CameraSessionConfig config;
};
