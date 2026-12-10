cd LiteRT-LM || exit 1

HEAD_COMMIT="$(git rev-parse HEAD)"

PLUGIN_DIR="../../UAI.LiteRTLM/Packages/com.uralstech.uai.litertlm/Runtime/Plugins"

BUILT_SYMBOL="liblitert-lm"
BUILD_DIR="./bazel-bin/c"

PREBUILTS_DIR="./prebuilt"

CLEANUP_FILES=""
trap 'for file in ${CLEANUP_FILES}; do rm -rf "${file}"; done' EXIT

PREBUILT_LIBS_COMMON="libGemmaModelConstraintProvider"

build() {
    local config="$1"
    shift

    bazel build                     \
        --config="${config}"        \
        -c opt "$@"                 \
        //c:litert-lm || return 1

}

force_copy_file() {
    local src_file="$1"
    local dst_file="$2"

    rm -f "${dst_file}"
    cp "${src_file}" "${dst_file}"
}

copy_common_libs() {
    local platform="$1"
    local arch="$2"
    local extension="$3"
    local plugin_subdir="$4"
    local platform_libs="$5"

    local src="${PREBUILTS_DIR}/${platform}_${arch}"
    local dst="${PLUGIN_DIR}/${plugin_subdir}/${arch}"

    mkdir -p "${dst}"
    for lib in ${PREBUILT_LIBS_COMMON} ${platform_libs}; do

        force_copy_file                     \
            "${src}/${lib}.${extension}"    \
            "${dst}/${lib}.${extension}"
    done

    force_copy_file                                 \
        "${BUILD_DIR}/${BUILT_SYMBOL}.${extension}" \
        "${dst}/${BUILT_SYMBOL}.${extension}"
}

# ----------------- APPLY VERSION SPECIFIC PATCH(ES) ------------------

# LITERTLM_PATCH="../Patches/v0.20.1-rev.1.patch"
if [[ -n "${LITERTLM_PATCH:-}" ]]; then
    git apply "${LITERTLM_PATCH}"
fi


# ------------------------------  linux  ------------------------------

build linux_x86_64 || exit 1

copy_common_libs linux x86_64 so Linux "libwebgpu_dawn"

echo "LITERT_LM_REV = \"${HEAD_COMMIT}\"" > "${PLUGIN_DIR}/.build_sources.linux_x64.txt"
echo "LITERTLM_PATCH = \"${LITERTLM_PATCH}\"" >> "${PLUGIN_DIR}/.build_sources.linux_x64.txt"

if [[ -n "${LITERTLM_PATCH:-}" ]]; then
    git apply -R "${LITERTLM_PATCH}"
fi