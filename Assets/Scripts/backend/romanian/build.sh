cargo build --release

mv target/release/deps/libromanian.dylib ../../../Plugins
rm $(find . | grep libromanian.dylib)
